import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import LocationConfirmStep from "../app/(onboarding)/location-confirm";
import { encodeDraft, type LocationDraft } from "../lib/location-draft";
import { client, user } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router, setParams } from "../test-support/router";
import { fail, noContent, ok, type Routes } from "../test-support/server";

const draft: LocationDraft = {
  countryCode: "EG",
  countryId: "country-eg",
  countryName: "Egypt",
  cityId: null,
  cityName: "New Town",
  regionName: null,
  isCityMatched: false,
  address: "12 Tahrir Street",
  postalCode: null,
  latitude: 30,
  longitude: 31,
};

async function open(routes: Routes) {
  setParams({ draft: encodeDraft(draft) });
  const server = serveAs(user, routes);
  await renderApp(<LocationConfirmStep />);
  await screen.findByLabelText("Address");
  return server;
}

const next = () => fireEvent.press(screen.getByRole("button", { name: "Continue" }));

it("goes back to the map without a draft", async () => {
  serveAs(user);
  await renderApp(<LocationConfirmStep />);

  expect(await screen.findByText("redirect:/(onboarding)/location")).toBeOnTheScreen();
});

it("requires an address", async () => {
  const server = await open({});

  await fireEvent.changeText(screen.getByLabelText("Address"), "  ");
  await next();

  expect(screen.getByText("Enter your address.")).toBeOnTheScreen();
  expect(server.to("PUT /api/users/me/location")).toEqual([]);
});

it("suggests an unknown city, saves the edited address and finishes", async () => {
  const server = await open({
    "POST /api/locations/city-suggestions": noContent,
    "PUT /api/users/me/location": ok(client),
  });

  await fireEvent.changeText(screen.getByLabelText("Address"), " 12 Tahrir Street, flat 3 ");
  await fireEvent(screen.getByRole("switch", { name: "Keep my address private" }), "valueChange", false);
  await next();

  await waitFor(() => expect(router.replace).toHaveBeenCalledWith("/search"));
  expect(server.to("POST /api/locations/city-suggestions")[0]?.body).toEqual({
    countryCode: "EG",
    name: "New Town",
    latitude: 30,
    longitude: 31,
  });
  expect(server.to("PUT /api/users/me/location")[0]?.body).toMatchObject({
    city: "New Town",
    address: "12 Tahrir Street, flat 3",
    isAddressPrivate: false,
  });
});

it("still saves when the suggestion fails, and shows what the server rejects", async () => {
  const server = await open({
    "POST /api/locations/city-suggestions": fail(500),
    "PUT /api/users/me/location": fail(400, "Invalid", { Latitude: ["Outside the country."] }),
  });

  await next();

  expect(await screen.findByRole("alert")).toHaveTextContent("Outside the country.");
  expect(server.to("PUT /api/users/me/location")).toHaveLength(1);
});
