import { act, fireEvent, screen, waitFor } from "@testing-library/react-native";
import * as Location from "expo-location";
import type { ComponentProps } from "react";
import LocationStep from "../app/(onboarding)/location";
import type MapDom from "../components/MapDom";
import { egypt, user } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, ok, type Routes } from "../test-support/server";

let mockMap: ComponentProps<typeof MapDom> | null = null;

jest.mock("../components/MapDom", () => (props: ComponentProps<typeof MapDom>) => {
  mockMap = props;
  return null;
});
jest.mock("expo-location", () => ({
  Accuracy: { Balanced: 3 },
  requestForegroundPermissionsAsync: jest.fn(),
  getCurrentPositionAsync: jest.fn(),
}));

const permission = (granted: boolean) =>
  jest
    .mocked(Location.requestForegroundPermissionsAsync)
    .mockResolvedValue({ granted } as Location.LocationPermissionResponse);
const press = (name: string) => fireEvent.press(screen.getByRole("button", { name }));

async function open(routes: Routes = {}) {
  mockMap = null;
  const server = serveAs(user, { "GET /api/locations/countries": ok([egypt]), ...routes });
  await renderApp(<LocationStep />);
  await waitFor(() => expect(mockMap).not.toBeNull());
  return server;
}

it("flies to the device's position", async () => {
  permission(true);
  jest
    .mocked(Location.getCurrentPositionAsync)
    .mockResolvedValue({ coords: { latitude: 30.1, longitude: 31.2 } } as Location.LocationObject);
  await open();

  await press("Use my current location");

  expect(mockMap?.flyTo).toMatchObject({ latitude: 30.1, longitude: 31.2, zoom: 17 });
});

it.each([
  [false, "Location permission was denied. Search or move the map instead."],
  [true, "Couldn't find your location. Search or move the map instead."],
])("explains why the position is missing (permission %s)", async (granted, text) => {
  permission(granted);
  jest.mocked(Location.getCurrentPositionAsync).mockRejectedValue(new Error("no fix"));
  await open();

  await press("Use my current location");

  expect(screen.getByText(text)).toBeOnTheScreen();
});

it("searches an address and places the pin on the chosen result", async () => {
  const server = await open({
    "GET /api/locations/search": ok([{ label: "Tahrir Square", latitude: 30.04, longitude: 31.23 }]),
  });
  const field = screen.getByLabelText("Search an address");

  await fireEvent.changeText(field, "ta");
  await fireEvent(field, "submitEditing");
  expect(screen.getByText("Type at least 3 characters.")).toBeOnTheScreen();
  await fireEvent.changeText(field, "tahrir");
  await fireEvent(field, "submitEditing");
  await fireEvent.press(await screen.findByRole("button", { name: "Tahrir Square" }));

  expect(server.to("GET /api/locations/search")[0]?.query).toBe("q=tahrir&language=en");
  expect(mockMap?.flyTo).toMatchObject({ latitude: 30.04, longitude: 31.23 });
  expect(screen.queryByText("Search results")).not.toBeOnTheScreen();
});

it("says when the search itself failed", async () => {
  await open({ "GET /api/locations/search": fail(500) });
  const field = screen.getByLabelText("Search an address");

  await fireEvent.changeText(field, "tahrir");
  await fireEvent(field, "submitEditing");

  expect(await screen.findByText("Couldn't load results. Try again.")).toBeOnTheScreen();
});

it("offers retry when the countries did not load, and goes back to the role", async () => {
  const server = serveAs(user, { "GET /api/locations/countries": fail(500) });
  await renderApp(<LocationStep />);

  await screen.findByText("Couldn't load the map. Try again.");
  server.routes["GET /api/locations/countries"] = ok([egypt]);
  await act(async () => {
    await press("Try again");
  });
  await waitFor(() => expect(screen.queryByText("Couldn't load the map. Try again.")).not.toBeOnTheScreen());
  await press("Back");

  expect(router.replace).toHaveBeenCalledWith("/(onboarding)/role");
});
