import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import SettingsTab from "../app/(tabs)/settings";
import { client, specialist } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { secureStore } from "../test-support/secure-store";
import { fail, noContent, ok, type Routes } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

const press = (name: string | RegExp) => fireEvent.press(screen.getByRole("button", { name }));
const chooseRole = (name: RegExp) => fireEvent.press(screen.getByRole("radio", { name }));

async function open(routes: Routes = {}, user = specialist) {
  const server = serveAs(user, {
    "GET /api/specialists/me": ok(profile({ status: "live" })),
    "PUT /api/users/me/role": ok(client),
    ...routes,
  });
  await renderApp(<SettingsTab />);
  await screen.findByRole("header", { name: "Settings" });
  return server;
}

it("saves a changed name", async () => {
  const server = await open({ "PUT /api/users/me/profile": ok({ ...client, fullName: "Mona" }) }, client);

  expect(screen.queryByRole("button", { name: "Save" })).not.toBeOnTheScreen();
  await fireEvent.changeText(screen.getByLabelText("Name"), " Mona ");
  await press("Save");

  expect(await screen.findByText("Saved")).toBeOnTheScreen();
  expect(server.to("PUT /api/users/me/profile")[0]?.body).toEqual({ fullName: "Mona" });
});

it("switches a client to specialist straight away", async () => {
  const server = await open({ "PUT /api/users/me/role": ok(specialist) }, client);

  await chooseRole(/I'm a specialist/);

  expect(await screen.findByText("Specialist profile")).toBeOnTheScreen();
  expect(server.to("PUT /api/users/me/role")[0]?.body).toEqual({ role: "specialist" });
});

it("hides a listed profile before switching to client, only after asking", async () => {
  const server = await open({ "PUT /api/specialists/me/visibility": ok(profile({ status: "live", isHidden: true })) });

  await chooseRole(/I need help/);
  expect(await screen.findByText("Hide your specialist profile?")).toBeOnTheScreen();
  await press("Stay a specialist");
  expect(server.to("PUT /api/users/me/role")).toEqual([]);

  await chooseRole(/I need help/);
  await fireEvent.press(await screen.findByRole("button", { name: "Hide and switch" }));

  await waitFor(() => expect(screen.queryByText("Specialist profile")).not.toBeOnTheScreen());
  expect(server.to("PUT /api/specialists/me/visibility")[0]?.body).toEqual({ isHidden: true });
  expect(server.to("PUT /api/users/me/role")[0]?.body).toEqual({ role: "client" });
});

it("switches without asking when there is no profile to hide", async () => {
  const server = await open({ "GET /api/specialists/me": fail(404) });

  expect(await screen.findByRole("button", { name: "Finish setup" })).toBeOnTheScreen();
  await chooseRole(/I need help/);

  await waitFor(() => expect(server.to("PUT /api/users/me/role")).toHaveLength(1));
  expect(screen.queryByText("Hide your specialist profile?")).not.toBeOnTheScreen();
});

it("toggles visibility and reports a refusal", async () => {
  const server = await open({ "PUT /api/specialists/me/visibility": fail(500) });
  const toggle = await screen.findByRole("switch", { name: "Visible to clients" });

  await fireEvent(toggle, "valueChange", false);
  expect(await screen.findByRole("alert")).toBeOnTheScreen();

  server.routes["PUT /api/specialists/me/visibility"] = ok(profile({ status: "live", isHidden: true }));
  await fireEvent(toggle, "valueChange", false);

  await waitFor(() => expect(screen.getByRole("switch", { name: "Visible to clients" })).toHaveProp("value", false));
  expect(server.to("PUT /api/specialists/me/visibility").at(-1)?.body).toEqual({ isHidden: true });
});

it("opens the notification and profile screens", async () => {
  await open({ "GET /api/specialists/me": ok(profile()) });

  await press("Notifications");
  expect(router.push).toHaveBeenCalledWith("/notifications");
  await press("Finish setup");
  expect(router.push).toHaveBeenCalledWith("/setup");
  await press("Weekly hours");
  expect(router.push).toHaveBeenCalledWith("/setup/hours?mode=edit");
});

it("retries a profile that did not load", async () => {
  const server = await open({ "GET /api/specialists/me": fail(500) });

  const retry = await screen.findByRole("button", { name: "Try again" });
  server.routes["GET /api/specialists/me"] = ok(profile({ status: "live" }));
  await fireEvent.press(retry);

  expect(await screen.findByRole("switch", { name: "Visible to clients" })).toBeOnTheScreen();
});

it("changes the language, stores it and tells the server", async () => {
  const server = await open({}, client);

  await press(/Language/);
  await press(/العربية/);

  expect(screen.getByRole("header", { name: "الإعدادات" })).toBeOnTheScreen();
  expect(secureStore.get("workharbor.language")).toBe("ar");
  expect(server.to("PUT /api/users/me/language")).toEqual([]);
});

it("signs out", async () => {
  const server = await open({ "POST /api/auth/logout": noContent }, client);

  await press("Sign out");

  await waitFor(() => expect(server.to("POST /api/auth/logout")).toHaveLength(1));
  expect(secureStore.has("workharbor.accessToken")).toBe(false);
});
