import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import RoleStep from "../app/(onboarding)/role";
import { user } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, noContent, ok } from "../test-support/server";

const fresh = { ...user, role: null };

it("saves the chosen role and moves to the next step", async () => {
  const server = serveAs(fresh, { "PUT /api/users/me/role": fail(500) });
  await renderApp(<RoleStep />);

  expect(await screen.findByRole("button", { name: "Continue" })).toBeDisabled();
  await fireEvent.press(screen.getByRole("radio", { name: /I need help/ }));
  await fireEvent.press(screen.getByRole("button", { name: "Continue" }));
  expect(await screen.findByRole("alert")).toBeOnTheScreen();

  server.routes["PUT /api/users/me/role"] = ok({ ...fresh, role: "client" });
  await fireEvent.press(screen.getByRole("button", { name: "Continue" }));

  await waitFor(() => expect(router.replace).toHaveBeenCalledWith("/(onboarding)/location"));
  expect(server.to("PUT /api/users/me/role").at(-1)?.body).toEqual({ role: "client" });
});

it("signs out on back", async () => {
  const server = serveAs(fresh, { "POST /api/auth/logout": noContent });
  await renderApp(<RoleStep />);

  await fireEvent.press(await screen.findByRole("button", { name: "Back" }));

  await waitFor(() => expect(server.to("POST /api/auth/logout")).toHaveLength(1));
});
