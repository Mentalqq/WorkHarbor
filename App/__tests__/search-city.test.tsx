import { act, renderHook, waitFor } from "@testing-library/react-native";
import type { ReactNode } from "react";
import { useSearchCity } from "../hooks/use-search-city";
import { LanguageProvider } from "../lib/language";
import { SessionProvider } from "../lib/session";
import { client } from "../test-support/fixtures";
import { serveAs } from "../test-support/render";
import { secureStore } from "../test-support/secure-store";
import { ok, type Routes } from "../test-support/server";

const key = "workharbor.searchCity.user-1";
const reverse = "GET /api/locations/reverse";

function Providers({ children }: { children: ReactNode }) {
  return (
    <LanguageProvider>
      <SessionProvider>{children}</SessionProvider>
    </LanguageProvider>
  );
}

async function start(routes: Routes, user = client) {
  const server = serveAs(user, routes);
  const hook = await renderHook(useSearchCity, { wrapper: Providers });
  await waitFor(() => expect(hook.result.current.state.status).not.toBe("loading"));
  return { server, value: () => hook.result.current };
}

it("takes the city under the pin and remembers it", async () => {
  const { value } = await start({ [reverse]: ok({ cityId: "city-cairo", cityName: "Cairo" }) });

  expect(value().state).toEqual({ status: "ready", city: { id: "city-cairo", name: "Cairo" } });
  expect(JSON.parse(secureStore.get(key) ?? "{}")).toEqual({ id: "city-cairo", name: "Cairo" });
});

it("prefers the remembered city and does not look the pin up", async () => {
  secureStore.set(key, JSON.stringify({ id: "city-giza", name: "Giza" }));

  const { value, server } = await start({});

  expect(value().state).toMatchObject({ city: { id: "city-giza" } });
  expect(server.to(reverse)).toEqual([]);
});

it("asks the user when there is no pin, or the stored value is unreadable", async () => {
  secureStore.set(key, "not json");

  const { value } = await start({}, { ...client, location: null });

  expect(value().state.status).toBe("pick");
  await act(async () => value().choose({ id: "city-giza", name: "Giza" }));
  expect(value().state).toMatchObject({ city: { name: "Giza" } });
});
