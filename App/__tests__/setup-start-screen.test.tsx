import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import SetupStart from "../app/setup/index";
import Publish from "../app/setup/publish";
import { specialist } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, ok, type Routes } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

const me = "GET /api/specialists/me";
const create = "POST /api/specialists/me";
const reverse = "GET /api/locations/reverse";

async function open(routes: Routes, user = specialist) {
  const server = serveAs(user, { [me]: fail(404), ...routes });
  await renderApp(<SetupStart />);
  return server;
}

it("resumes an existing draft at the first missing step", async () => {
  await open({ [me]: ok(profile()) });

  expect(await screen.findByText("redirect:/setup/about")).toBeOnTheScreen();
});

it("goes to the go-live step for a live profile", async () => {
  await open({ [me]: ok(profile({ status: "live" })) });

  expect(await screen.findByText("redirect:/setup/publish")).toBeOnTheScreen();
});

it("creates the profile in the city under the saved pin", async () => {
  const server = await open({ [reverse]: ok({ cityId: "city-cairo" }), [create]: ok(profile()) });

  expect(await screen.findByText("redirect:/setup/about")).toBeOnTheScreen();
  expect(server.to(create)[0]?.body).toEqual({ cityId: "city-cairo" });
});

it("asks for a city when the pin matches none", async () => {
  const server = await open({
    [reverse]: fail(404),
    "GET /api/locations/regions": ok([{ id: "region-1", name: "Giza" }]),
    "GET /api/locations/cities": ok([{ id: "city-giza", name: "Dokki" }]),
    [create]: fail(500),
  });
  const press = (name: string | RegExp) => fireEvent.press(screen.getByRole("button", { name }));

  await fireEvent.press(await screen.findByRole("button", { name: /Region/ }));
  await fireEvent.press(await screen.findByRole("button", { name: "Giza" }));
  await press(/^City/);
  await fireEvent.press(await screen.findByRole("button", { name: "Dokki" }));
  await press("Continue");
  expect(await screen.findByRole("alert")).toBeOnTheScreen();

  server.routes[create] = ok(profile());
  await press("Continue");

  expect(await screen.findByText("redirect:/setup/about")).toBeOnTheScreen();
  expect(server.to(create).at(-1)?.body).toEqual({ cityId: "city-giza" });
});

it("says why cities cannot be listed without an address", async () => {
  await open({}, { ...specialist, location: null });

  expect(await screen.findByText("Your address is missing, so we can't list cities.")).toBeOnTheScreen();
});

it("uses the profile that already exists when creating conflicts", async () => {
  const server = await open({ [reverse]: ok({ cityId: "city-cairo" }), [create]: fail(409) });
  await waitFor(() => expect(server.to(create)).toHaveLength(1));
  server.routes[me] = ok(profile());

  await waitFor(() => expect(server.to(me).length).toBeGreaterThan(1));
});

it("offers retry when creating fails", async () => {
  const server = await open({ [reverse]: ok({ cityId: "city-cairo" }), [create]: fail(500) });

  const retry = await screen.findByRole("button", { name: "Try again" });
  server.routes[create] = ok(profile());
  await fireEvent.press(retry);

  expect(await screen.findByText("redirect:/setup/about")).toBeOnTheScreen();
});

it("sends a step back to the start when there is no profile", async () => {
  serveAs(specialist, { [me]: fail(404) });
  await renderApp(<Publish />);

  expect(await screen.findByText("redirect:/setup")).toBeOnTheScreen();
});

it("retries a step whose profile did not load", async () => {
  const server = serveAs(specialist, { [me]: fail(500) });
  await renderApp(<Publish />);

  const retry = await screen.findByRole("button", { name: "Try again" });
  server.routes[me] = ok(profile({ status: "live" }));
  await fireEvent.press(retry);
  await fireEvent.press(await screen.findByRole("button", { name: "Done" }));

  expect(router.dismissTo).toHaveBeenCalledWith("/bookings");
});
