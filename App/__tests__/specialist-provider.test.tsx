import { act, renderHook, waitFor } from "@testing-library/react-native";
import type { ReactNode } from "react";
import { SessionProvider } from "../lib/session";
import { SpecialistProvider, useSpecialist } from "../lib/specialist";
import { client, specialist } from "../test-support/fixtures";
import { serveAs } from "../test-support/render";
import { fail, ok, type Route } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

const me = "GET /api/specialists/me";

function Providers({ children }: { children: ReactNode }) {
  return (
    <SessionProvider>
      <SpecialistProvider>{children}</SpecialistProvider>
    </SessionProvider>
  );
}

async function start(route: Route, user = specialist) {
  const server = serveAs(user, { [me]: route });
  const hook = await renderHook(useSpecialist, { wrapper: Providers });
  return { server, value: () => hook.result.current };
}

it.each([
  ["ready", ok(profile())],
  ["missing", fail(404)],
  ["error", fail(500)],
])("reports the profile as %s", async (status, route) => {
  const { value } = await start(route);

  await waitFor(() => expect(value().state.status).toBe(status));
});

it("reloads from scratch, refreshes in place and accepts a new profile", async () => {
  const { value, server } = await start(fail(500));
  await waitFor(() => expect(value().state.status).toBe("error"));

  server.routes[me] = ok(profile());
  await act(async () => value().reload());
  await waitFor(() => expect(value().state.status).toBe("ready"));

  server.routes[me] = ok(profile({ status: "live" }));
  await act(() => value().refresh());
  expect(value().state).toMatchObject({ profile: { status: "live" } });

  await act(async () => value().setProfile(profile({ bio: "New" })));
  expect(value().state).toMatchObject({ profile: { bio: "New" } });
});

it("asks for no profile for a client", async () => {
  const { value, server } = await start(ok(profile()), client);
  await waitFor(() => expect(server.calls.length).toBeGreaterThan(0));

  await act(async () => value().setProfile(profile()));

  expect(value().state.status).toBe("loading");
  expect(server.to(me)).toEqual([]);
});
