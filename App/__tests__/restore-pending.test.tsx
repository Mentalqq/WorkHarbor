import { act, render, screen, waitFor } from "@testing-library/react-native";
import type { ReactElement, ReactNode } from "react";
import TabsLayout from "../app/(tabs)/_layout";
import BookingRoute from "../app/booking/[id]";
import { SessionGate } from "../components/SessionGate";
import { LanguageProvider } from "../lib/language";
import { SessionProvider } from "../lib/session";
import { tokenStorage, type Tokens } from "../lib/token-storage";
import { deferred } from "../test-support/deferred";
import { booking, client } from "../test-support/fixtures";
import { setParams } from "../test-support/router";
import { secureStore } from "../test-support/secure-store";
import { storeTokens } from "../test-support/render";
import { fail, ok, serve, type Route } from "../test-support/server";

function Providers({ children }: { children: ReactNode }) {
  return (
    <LanguageProvider>
      <SessionProvider>{children}</SessionProvider>
    </LanguageProvider>
  );
}

// As the real server does: anything sent without a token is refused, and so is the refresh it provokes.
const guarded =
  (body: unknown): Route =>
  (call) =>
    call.token ? ok(body) : fail(401);

async function openWhileRestoring(ui: ReactElement) {
  storeTokens();
  const stored = deferred<Tokens | null>();
  jest.spyOn(tokenStorage, "load").mockReturnValue(stored.promise);
  const server = serve({
    "GET /api/users/me": guarded(client),
    "GET /api/conversations/unread-count": guarded({ count: 2 }),
    "GET /api/bookings/booking-1": guarded(booking()),
    "POST /api/auth/refresh": fail(401),
  });
  await render(ui, { wrapper: Providers });
  await act(() => new Promise<void>((resolve) => setImmediate(() => resolve())));

  return {
    server,
    finishRestore: () => act(async () => stored.resolve({ accessToken: "access-old", refreshToken: "refresh-old" })),
  };
}

function expectNothingAnonymous(server: ReturnType<typeof serve>) {
  expect(server.calls.filter((call) => call.token === null)).toEqual([]);
  expect(secureStore.get("workharbor.refreshToken")).toBe("refresh-old");
}

it("the tabs ask for nothing until the session is restored", async () => {
  const { server, finishRestore } = await openWhileRestoring(<TabsLayout />);

  expect(server.calls).toEqual([]);
  await finishRestore();

  expect(await screen.findByText("Messages (2)")).toBeOnTheScreen();
  expectNothingAnonymous(server);
});

it("no route is mounted until the session is restored", async () => {
  setParams({ id: "booking-1" });
  const { server, finishRestore } = await openWhileRestoring(
    <SessionGate>
      <BookingRoute />
    </SessionGate>,
  );

  expect(server.calls).toEqual([]);
  await finishRestore();

  await waitFor(() => expect(screen.getByRole("header", { name: "Booking" })).toBeOnTheScreen());
  expectNothingAnonymous(server);
});
