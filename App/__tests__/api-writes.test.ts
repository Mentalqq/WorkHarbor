import { deferred } from "../test-support/deferred";
import { session, user } from "../test-support/fixtures";

jest.mock("../lib/config", () => ({ ...jest.requireActual("../lib/config"), apiUrl: "http://accountApi.test" }));
jest.mock("../lib/token-storage", () => ({
  tokenStorage: { save: jest.fn(), load: jest.fn(), clear: jest.fn() },
}));
jest.mock("../lib/upload-part", () => ({ uploadPart: () => new Blob(["photo"]) }));

let sessionModule: typeof import("../lib/token-session");
let accountApi: typeof import("../lib/account-api").accountApi;
let filesModule: typeof import("../lib/files-api");

function reply(status: number, body: unknown): Response {
  return { status, ok: status < 300, headers: { get: () => null }, json: async () => body } as unknown as Response;
}

const flush = () => new Promise<void>((resolve) => setImmediate(() => resolve()));

beforeEach(async () => {
  jest.resetModules();
  sessionModule = jest.requireActual<typeof import("../lib/token-session")>("../lib/token-session");
  accountApi = jest.requireActual<typeof import("../lib/account-api")>("../lib/account-api").accountApi;
  filesModule = jest.requireActual<typeof import("../lib/files-api")>("../lib/files-api");
  await sessionModule.storeSession(session("old"));
});

it("sends a photo as multipart and repeats it after refreshing an expired token", async () => {
  const fetch = jest.spyOn(globalThis, "fetch").mockImplementation(async (input, init) => {
    if (String(input).endsWith("/api/auth/refresh")) return reply(200, session("new"));
    const headers = init?.headers as Record<string, string>;
    return headers.Authorization === "Bearer access-new" ? reply(201, { fileId: "file-1" }) : reply(401, null);
  });

  await expect(filesModule.filesApi.uploadPhoto("workPhoto", { uri: "file:///p.jpg", name: "p.jpg" })).resolves.toEqual({
    fileId: "file-1",
  });

  const uploads = fetch.mock.calls.filter(([input]) => String(input).endsWith("/api/files/photos"));
  expect(uploads).toHaveLength(2);
  for (const [, init] of uploads) {
    expect(init?.body).toBeInstanceOf(FormData);
    expect(init?.headers).not.toHaveProperty("Content-Type");
  }
});

it("writes the account one request at a time, so sign-up cannot collide with itself", async () => {
  const first = deferred<Response>();
  const fetch = jest
    .spyOn(globalThis, "fetch")
    .mockImplementationOnce(() => first.promise)
    .mockImplementation(async () => reply(200, user));

  const name = accountApi.updateProfile("Test User");
  const language = accountApi.updateLanguage("ar");
  await flush();
  expect(fetch).toHaveBeenCalledTimes(1);

  first.resolve(reply(409, { title: "Conflict." }));
  await expect(name).rejects.toMatchObject({ status: 409 });
  await expect(language).resolves.toEqual(user);
  expect(fetch.mock.calls.map(([input]) => String(input))).toEqual([
    "http://accountApi.test/api/users/me/profile",
    "http://accountApi.test/api/users/me/language",
  ]);
});
