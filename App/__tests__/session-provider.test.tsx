import { act, renderHook, waitFor } from "@testing-library/react-native";
import { accountApi } from "../lib/account-api";
import { SessionProvider, useSession } from "../lib/session";
import { client, session } from "../test-support/fixtures";
import { secureStore } from "../test-support/secure-store";
import { storeTokens } from "../test-support/render";
import { fail, noContent, offline, ok, serve, type Routes } from "../test-support/server";

async function start(routes: Routes, { tokens = true } = {}) {
  if (tokens) storeTokens();
  const server = serve(routes);
  const hook = await renderHook(useSession, { wrapper: SessionProvider });
  await waitFor(() => expect(hook.result.current.status).not.toBe("loading"));
  return { server, state: () => hook.result.current };
}

const storedRefreshToken = () => secureStore.get("workharbor.refreshToken");

it("restores the user from stored tokens", async () => {
  const { state } = await start({ "GET /api/users/me": ok(client) });

  expect(state()).toMatchObject({ status: "signedIn", user: client });
});

it("is signed out without tokens, and asks the server nothing", async () => {
  const { state, server } = await start({}, { tokens: false });

  expect(state().status).toBe("signedOut");
  expect(server.calls).toEqual([]);
});

it.each([
  ["offline", offline],
  ["a server error", fail(500)],
])("keeps the tokens and reports unreachable on %s", async (_name, route) => {
  const { state } = await start({ "GET /api/users/me": route });

  expect(state()).toMatchObject({ status: "unreachable", user: null });
  expect(storedRefreshToken()).toBe("refresh-old");
});

it("signs the user in when a retry reaches the server", async () => {
  const { state, server } = await start({ "GET /api/users/me": offline });

  server.routes["GET /api/users/me"] = ok(client);
  await act(async () => state().retryRestore());

  await waitFor(() => expect(state().status).toBe("signedIn"));
  expect(server.to("GET /api/users/me")).toHaveLength(2);
});

it("is signed out, not unreachable, when the stored session is no longer accepted", async () => {
  const { state } = await start({ "GET /api/users/me": fail(401), "POST /api/auth/refresh": fail(401) });

  expect(state().status).toBe("signedOut");
  expect(storedRefreshToken()).toBeUndefined();
});

it("is unreachable when renewing an expired token fails on the network", async () => {
  const { state } = await start({ "GET /api/users/me": fail(401), "POST /api/auth/refresh": offline });

  expect(state().status).toBe("unreachable");
  expect(storedRefreshToken()).toBe("refresh-old");
});

it("signs in with a phone code and stores the tokens", async () => {
  const { state, server } = await start({ "POST /api/auth/phone/verify": ok(session("new")) }, { tokens: false });

  await act(async () => {
    await state().signInWithPhone("+201000000000", "123456");
  });

  expect(server.to("POST /api/auth/phone/verify")[0]?.body).toEqual({ phone: "+201000000000", code: "123456" });
  expect(state().status).toBe("signedIn");
  expect(storedRefreshToken()).toBe("refresh-new");
});

it("signs in with an external provider's token", async () => {
  const { state, server } = await start({ "POST /api/auth/external": ok(session("new")) }, { tokens: false });

  await act(async () => {
    await state().signInWithProvider("apple");
  });

  expect(server.to("POST /api/auth/external")[0]?.body).toMatchObject({
    provider: "apple",
    idToken: expect.stringMatching(/^mock:.+:dev\.apple\./),
  });
  expect(state().status).toBe("signedIn");
});

it("reloads the user on request", async () => {
  const { state, server } = await start({ "GET /api/users/me": ok(client) });

  server.routes["GET /api/users/me"] = ok({ ...client, fullName: "New Name" });
  await act(() => state().refreshUser());

  expect(state().user?.fullName).toBe("New Name");
});

it("signs out and revokes the tokens", async () => {
  const { state, server } = await start({ "GET /api/users/me": ok(client), "POST /api/auth/logout": noContent });

  await act(() => state().signOut());

  expect(state().status).toBe("signedOut");
  expect(storedRefreshToken()).toBeUndefined();
  expect(server.to("POST /api/auth/logout")[0]?.token).toBe("access-old");
});

it("signs out when a later request finds the session lost", async () => {
  const { state, server } = await start({ "GET /api/users/me": ok(client) });

  server.routes["GET /api/users/me"] = fail(401);
  server.routes["POST /api/auth/refresh"] = fail(401);
  await act(async () => {
    await expect(accountApi.getMe()).rejects.toMatchObject({ status: 401 });
  });

  expect(state().status).toBe("signedOut");
});
