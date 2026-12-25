import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import Payments from "../app/setup/payments";
import { specialist } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { ok } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

it("needs a method, then saves the chosen ones and walks on", async () => {
  const server = serveAs(specialist, {
    "GET /api/specialists/me": ok(profile({ paymentMethods: ["cash"] })),
    "PUT /api/specialists/me/payment-methods": ok(profile()),
  });
  await renderApp(<Payments />);
  const next = () => fireEvent.press(screen.getByRole("button", { name: "Continue" }));

  await fireEvent.press(await screen.findByRole("checkbox", { name: "Cash" }));
  await next();
  expect(screen.getByRole("alert")).toHaveTextContent("Pick at least one payment method.");
  await fireEvent.press(screen.getByRole("checkbox", { name: "Direct transfer" }));
  await next();

  await waitFor(() => expect(router.push).toHaveBeenCalledWith("/setup/hours"));
  expect(server.to("PUT /api/specialists/me/payment-methods")[0]?.body).toEqual({ methods: ["directtransfer"] });
});
