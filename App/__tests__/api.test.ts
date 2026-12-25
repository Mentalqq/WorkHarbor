import { deferred } from "../test-support/deferred";
import { session, user } from "../test-support/fixtures";

jest.mock("../lib/config", () => ({ ...jest.requireActual("../lib/config"), apiUrl: "http://accountApi.test" }));
jest.mock("../lib/token-storage", () => ({
  tokenStorage: { save: jest.fn(), load: jest.fn(), clear: jest.fn() },
}));

type Call = { path: string; token: string | null; body: unknown };
type Reply = { status: number; body?: unknown; retryAfter?: string };
type Handler = (call: Call) => Reply | Promise<Reply>;

let sessionModule: typeof import("../lib/token-session");
let accountApi: typeof import("../lib/account-api").accountApi;
let storage: jest.Mocked<typeof import("../lib/token-storage").tokenStorage>;
let calls: Call[];

function serve(handler: Handler) {
  jest.spyOn(globalThis, "fetch").mockImplementation(async (input, init) => {
    const headers = new Map(Object.entries(init?.headers ?? {}));
    const authorization = headers.get("Authorization");
    const call: Call = {
      path: String(input).replace("http://accountApi.test", ""),
      token: typeof authorization === "string" ? authorization.replace("Bearer ", "") : null,
      body: typeof init?.body === "string" ? JSON.parse(init.body) : null,
    };
    calls.push(call);
    const reply = await handler(call);
    return {
      status: reply.status,
      ok: reply.status >= 200 && reply.status < 300,
      headers: { get: (name: string) => (name === "Retry-After" ? (reply.retryAfter ?? null) : null) },
      json: async () => {
        if (reply.body === undefined) throw new SyntaxError("no body");
        return reply.body;
      },
    } as Response;
  });
}

const expiredThenRenewed: Handler = ({ path, token }) => {
  if (path === "/api/auth/refresh") return { status: 200, body: session("new") };
  return token === "access-new" ? { status: 200, body: user } : { status: 401 };
};

const callsTo = (path: string) => calls.filter((call) => call.path === path);
const flush = () => new Promise<void>((resolve) => setImmediate(() => resolve()));

beforeEach(async () => {
  jest.resetModules();
  sessionModule = jest.requireActual<typeof import("../lib/token-session")>("../lib/token-session");
  accountApi = jest.requireActual<typeof import("../lib/account-api")>("../lib/account-api").accountApi;
  storage = jest.mocked(jest.requireMock<typeof import("../lib/token-storage")>("../lib/token-storage").tokenStorage);
  calls = [];
  await sessionModule.storeSession(session("old"));
  storage.save.mockClear();
});

describe("refresh on 401", () => {
  it("refreshes once, stores the new tokens and retries the request", async () => {
    serve(expiredThenRenewed);

    await expect(accountApi.getMe()).resolves.toEqual(user);

    expect(calls.map((call) => [call.path, call.token])).toEqual([
      ["/api/users/me", "access-old"],
      ["/api/auth/refresh", null],
      ["/api/users/me", "access-new"],
    ]);
    expect(callsTo("/api/auth/refresh")[0]?.body).toEqual({ refreshToken: "refresh-old" });
    expect(storage.save).toHaveBeenCalledWith({ accessToken: "access-new", refreshToken: "refresh-new" });
  });

  it("shares one refresh between parallel 401s", async () => {
    serve(expiredThenRenewed);

    await Promise.all([accountApi.getMe(), accountApi.getMe()]);

    expect(callsTo("/api/auth/refresh")).toHaveLength(1);
  });

  it("clears the session and reports it lost when the refresh is rejected", async () => {
    serve(() => ({ status: 401 }));
    const lost = jest.fn();
    sessionModule.onSessionLost(lost);

    await expect(accountApi.getMe()).rejects.toMatchObject({ status: 401 });

    expect(storage.clear).toHaveBeenCalled();
    expect(lost).toHaveBeenCalledTimes(1);
  });

  it("loses the session when the retry is rejected too", async () => {
    serve(({ path }) => (path === "/api/auth/refresh" ? { status: 200, body: session("new") } : { status: 401 }));
    const lost = jest.fn();
    sessionModule.onSessionLost(lost);

    await expect(accountApi.getMe()).rejects.toMatchObject({ status: 401 });

    expect(lost).toHaveBeenCalledTimes(1);
  });

  it("keeps the tokens when the refresh fails on the network", async () => {
    serve(({ path }) => {
      if (path === "/api/auth/refresh") throw new TypeError("offline");
      return { status: 401 };
    });
    const lost = jest.fn();
    sessionModule.onSessionLost(lost);

    await expect(accountApi.getMe()).rejects.toMatchObject({ status: 0 });
    await expect(accountApi.getMe()).rejects.toMatchObject({ status: 0 });

    expect(storage.clear).not.toHaveBeenCalled();
    expect(lost).not.toHaveBeenCalled();
    expect(callsTo("/api/users/me").map((call) => call.token)).toEqual(["access-old", "access-old"]);
  });
});

describe("signing out", () => {
  it("clears local tokens without waiting for the server, then revokes", async () => {
    const logout = deferred<Reply>();
    serve(() => logout.promise);

    await sessionModule.endSession();

    expect(storage.clear).toHaveBeenCalled();
    expect(calls).toEqual([{ path: "/api/auth/logout", token: "access-old", body: null }]);
    logout.resolve({ status: 204 });
  });

  it("refreshes to revoke when the access token has expired, without storing the result", async () => {
    serve(({ path, token }) => {
      if (path === "/api/auth/refresh") return { status: 200, body: session("new") };
      return token === "access-new" ? { status: 204 } : { status: 401 };
    });

    await sessionModule.endSession();
    await flush();

    expect(calls.map((call) => [call.path, call.token])).toEqual([
      ["/api/auth/logout", "access-old"],
      ["/api/auth/refresh", null],
      ["/api/auth/logout", "access-new"],
    ]);
    expect(storage.save).not.toHaveBeenCalled();
  });

  it.each([
    ["stays signed out", null],
    ["leaves a newer session alone", session("next")],
  ])("%s when a refresh finishes afterwards", async (_name, nextSession) => {
    const refresh = deferred<Reply>();
    serve(({ path }) => {
      if (path === "/api/auth/refresh") return refresh.promise;
      return path === "/api/auth/logout" ? { status: 204 } : { status: 401 };
    });
    const lost = jest.fn();
    sessionModule.onSessionLost(lost);

    const request = accountApi.getMe();
    const rejected = expect(request).rejects.toMatchObject({ status: 401 });
    await flush();
    await sessionModule.endSession();
    if (nextSession) await sessionModule.storeSession(nextSession);
    storage.save.mockClear();
    storage.clear.mockClear();

    refresh.resolve({ status: 200, body: session("late") });
    await rejected;
    await flush();

    expect(storage.save).not.toHaveBeenCalled();
    expect(storage.clear).not.toHaveBeenCalled();
    expect(lost).not.toHaveBeenCalled();
    expect(callsTo("/api/auth/logout").map((call) => call.token)).toContain("access-late");
  });
});

describe("errors", () => {
  it("reads the title and field errors from ProblemDetails", async () => {
    serve(() => ({ status: 400, body: { title: "Invalid", errors: { Phone: ["Bad number", 5], Code: "nope" } } }));

    await expect(accountApi.requestOtp("+20")).rejects.toMatchObject({
      status: 400,
      message: "Invalid",
      errors: { Phone: ["Bad number"] },
      retryAfterSeconds: null,
    });
  });

  it("falls back to the status when the body is not JSON", async () => {
    serve(() => ({ status: 500 }));

    await expect(accountApi.requestOtp("+20")).rejects.toMatchObject({ message: "HTTP 500", errors: {} });
  });

  it.each([
    [429, "30", 30],
    [429, "Wed, 21 Oct 2026 07:28:00 GMT", null],
    [429, "-1", null],
    [429, undefined, null],
    [503, "30", null],
  ])("status %i with Retry-After %s gives %s seconds", async (status, retryAfter, expected) => {
    serve(() => ({ status, retryAfter }));

    await expect(accountApi.requestOtp("+20")).rejects.toMatchObject({ retryAfterSeconds: expected });
  });
});
