import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import NotificationSettings from "../app/notifications";
import Step from "../app/setup/notifications";
import { client, specialist } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, ok } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

const get = "GET /api/notification-preferences";
const put = "PUT /api/notification-preferences";
const saved = ok({ categories: [{ category: "messages", push: true, sound: false }] });

it("saves a client's choices without the specialist-only category", async () => {
  const server = serveAs(client, { [get]: saved, [put]: fail(500) });
  await renderApp(<NotificationSettings />);

  await fireEvent(await screen.findByRole("switch", { name: "Sound: Messages" }), "valueChange", true);
  expect(screen.queryByText("New job requests")).not.toBeOnTheScreen();
  await fireEvent.press(screen.getByRole("button", { name: "Save" }));
  expect(await screen.findByRole("alert")).toBeOnTheScreen();
  expect(router.replace).not.toHaveBeenCalled();

  server.routes[put] = ok({ categories: [] });
  await fireEvent.press(screen.getByRole("button", { name: "Save" }));

  await waitFor(() => expect(router.replace).toHaveBeenCalledWith("/search"));
  expect(server.to(put).at(-1)?.body).toEqual({
    categories: [
      { category: "messages", push: true, sound: true },
      { category: "bookingupdates", push: false, sound: false },
      { category: "promotions", push: false, sound: false },
    ],
  });
});

it("cannot save before the choices load, and retries", async () => {
  const server = serveAs(specialist, { [get]: fail(500), "GET /api/specialists/me": ok(profile()) });
  await renderApp(<Step />);

  expect(await screen.findByRole("button", { name: "Try again" })).toBeOnTheScreen();
  expect(screen.getByRole("button", { name: "Continue" })).toBeDisabled();
  server.routes[get] = saved;
  await fireEvent.press(screen.getByRole("button", { name: "Try again" }));

  expect(await screen.findByText("New job requests")).toBeOnTheScreen();
});
