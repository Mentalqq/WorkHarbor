import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import SearchTab from "../app/(tabs)/search";
import { client, summary, trades } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { secureStore } from "../test-support/secure-store";
import { fail, noContent, ok, page, type Routes } from "../test-support/server";

const cityKey = "workharbor.searchCity.user-1";

async function open(routes: Routes = {}, { remembered = true } = {}) {
  if (remembered) secureStore.set(cityKey, JSON.stringify({ id: "city-cairo", name: "Cairo" }));
  const server = serveAs(client, {
    "GET /api/trades": ok(trades),
    "GET /api/specialists": page([summary]),
    "GET /api/specialists/saved": page([]),
    ...routes,
  });
  await renderApp(<SearchTab />);
  return server;
}

const press = (name: string | RegExp) => fireEvent.press(screen.getByRole("button", { name }));

it("lists the remembered city's specialists and opens one", async () => {
  const server = await open();

  expect(await screen.findByText("Specialists found: 1")).toBeOnTheScreen();
  expect(await screen.findByText("Plumbing")).toBeOnTheScreen();
  expect(server.to("GET /api/specialists")[0]?.query).toBe("cityId=city-cairo&sort=recommended&page=1&pageSize=20");

  await press("Mona Adel");
  expect(router.push).toHaveBeenCalledWith("/specialist/specialist-1");
});

it("applies the filters to the search and clears them", async () => {
  const server = await open();
  await screen.findByText("Specialists found: 1");

  await press("Filters");
  await fireEvent.press(await screen.findByRole("checkbox", { name: "Plumbing" }));
  await fireEvent.changeText(screen.getByLabelText("Highest price"), "-3");
  expect(screen.getByRole("button", { name: "Show results" })).toBeDisabled();
  await fireEvent.changeText(screen.getByLabelText("Highest price"), "200,5");
  await fireEvent.press(screen.getByRole("checkbox", { name: "Cash" }));
  await fireEvent(screen.getByRole("switch", { name: "Available now" }), "valueChange", true);
  await fireEvent.press(screen.getByRole("checkbox", { name: "Lowest price" }));
  await press("Show results");

  expect(await screen.findByRole("button", { name: "Filters (4)" })).toBeOnTheScreen();
  await waitFor(() =>
    expect(server.to("GET /api/specialists").at(-1)?.query).toBe(
      "cityId=city-cairo&tradeId=trade-1&maxPrice=200.5&paymentMethod=cash&availableNow=true&sort=pricelow&page=1&pageSize=20",
    ),
  );

  await press("Filters (4)");
  await press("Clear filters");
  expect(await screen.findByRole("button", { name: "Filters" })).toBeOnTheScreen();
});

it("saves a specialist at once and takes it back when the server refuses", async () => {
  const server = await open({ "PUT /api/specialists/specialist-1/saved": fail(500) });

  await fireEvent.press(await screen.findByRole("button", { name: "Save Mona Adel" }));

  expect(await screen.findByRole("alert")).toHaveTextContent("Something went wrong. Please try again.");
  expect(screen.getByRole("button", { name: "Save Mona Adel" })).toBeOnTheScreen();

  server.routes["PUT /api/specialists/specialist-1/saved"] = noContent;
  await press("Save Mona Adel");
  expect(await screen.findByRole("button", { name: "Remove Mona Adel from saved" })).toBeOnTheScreen();
});

it("shows the saved list with its own empty state", async () => {
  await open();

  await fireEvent.press(await screen.findByRole("tab", { name: "Saved" }));

  expect(await screen.findByText("Nothing saved yet")).toBeOnTheScreen();
  expect(screen.getByText("Saved: 0")).toBeOnTheScreen();
});

it("tells an empty search apart from a failed one, and retries", async () => {
  const server = await open({ "GET /api/specialists": fail(500) });

  expect(await screen.findByRole("alert")).toHaveTextContent("Something went wrong. Please try again.");
  expect(screen.queryByText("No specialists found")).not.toBeOnTheScreen();

  server.routes["GET /api/specialists"] = page([]);
  await press("Try again");

  expect(await screen.findByText("No specialists found")).toBeOnTheScreen();
  expect(screen.queryByRole("alert")).not.toBeOnTheScreen();
});

it("pages through a long result", async () => {
  const server = await open({ "GET /api/specialists": page([summary], 45) });

  expect(await screen.findByText("Page 1 of 3")).toBeOnTheScreen();
  await press("Next");

  expect(await screen.findByText("Page 2 of 3")).toBeOnTheScreen();
  expect(server.to("GET /api/specialists").at(-1)?.query).toContain("page=2");
});

it("asks for a city when the pin matches none, and remembers the pick", async () => {
  const server = await open(
    {
      "GET /api/locations/reverse": ok({ cityId: null, cityName: null }),
      "GET /api/locations/regions": ok([{ id: "region-1", name: "Giza" }]),
      "GET /api/locations/cities": ok([{ id: "city-giza", name: "Dokki" }]),
    },
    { remembered: false },
  );

  await fireEvent.press(await screen.findByRole("button", { name: /Region/ }));
  await fireEvent.press(await screen.findByRole("button", { name: "Giza" }));
  await press(/^City/);
  await fireEvent.press(await screen.findByRole("button", { name: "Dokki" }));
  await press("Continue");

  expect(await screen.findByText("Specialists found: 1")).toBeOnTheScreen();
  expect(server.to("GET /api/locations/cities")[0]?.query).toBe("regionId=region-1&q=");
  expect(JSON.parse(secureStore.get(cityKey) ?? "{}")).toEqual({ id: "city-giza", name: "Dokki" });
});

it("keeps the current city when changing it is cancelled", async () => {
  await open({ "GET /api/locations/regions": fail(500) });

  await fireEvent.press(await screen.findByRole("button", { name: /City/ }));
  await press(/Region/);
  expect(await screen.findByText("Couldn't load results. Try again.")).toBeOnTheScreen();
  await press("Keep the current city");

  expect(await screen.findByText("Specialists found: 1")).toBeOnTheScreen();
});
