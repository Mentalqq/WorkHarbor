import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import Services from "../app/setup/services";
import { specialist, trades } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router } from "../test-support/router";
import { fail, noContent, ok, type Routes } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

async function open(routes: Routes = {}) {
  const current = profile({
    trades: ["trade-1"],
    services: [{ id: "service-1", catalogServiceId: "catalog-1", tradeId: "trade-1", price: 150 }],
  });
  const server = serveAs(specialist, {
    "GET /api/specialists/me": ok(current),
    "GET /api/trades": ok(trades),
    ...routes,
  });
  await renderApp(<Services />);
  return server;
}

const next = () => fireEvent.press(screen.getByRole("button", { name: "Continue" }));
const check = (name: string) => fireEvent.press(screen.getByRole("checkbox", { name }));

it("requires at least one priced service", async () => {
  const server = await open();
  await screen.findByRole("header", { name: "Trades and services" });

  await check("Toilet repair");
  await next();
  expect(screen.getByRole("alert")).toHaveTextContent("Pick at least one service.");

  await check("Drain cleaning");
  await next();
  expect(screen.getByText("Enter a price above 0, with up to 2 decimals.")).toBeOnTheScreen();
  expect(server.calls.filter((call) => !call.route.startsWith("GET"))).toEqual([]);
});

it("sends only what changed", async () => {
  const server = await open({
    "PUT /api/specialists/me/services/service-1": ok(profile()),
    "POST /api/specialists/me/services": ok(profile()),
  });
  await screen.findByRole("header", { name: "Trades and services" });

  await fireEvent.changeText(screen.getByLabelText("Price for Toilet repair"), "175");
  await check("Drain cleaning");
  await fireEvent.changeText(screen.getByLabelText("Price for Drain cleaning"), "90.5");
  await next();

  await waitFor(() => expect(router.push).toHaveBeenCalledWith("/setup/payments"));
  expect(server.to("PUT /api/specialists/me/services/service-1")[0]?.body).toEqual({ price: 175 });
  expect(server.to("POST /api/specialists/me/services")[0]?.body).toEqual({
    catalogServiceId: "catalog-2",
    price: 90.5,
  });
  expect(server.to("PUT /api/specialists/me/trades")).toEqual([]);
});

it("removes a dropped service, adds a trade and shows a failed save", async () => {
  const server = await open({
    "DELETE /api/specialists/me/services/service-1": noContent,
    "PUT /api/specialists/me/trades": fail(500),
  });
  await screen.findByRole("header", { name: "Trades and services" });

  await check("Painting");
  await check("Toilet repair");
  await check("Drain cleaning");
  await fireEvent.changeText(screen.getByLabelText("Price for Drain cleaning"), "80");
  await next();

  expect(await screen.findByText("Something went wrong. Please try again.")).toBeOnTheScreen();
  expect(server.to("DELETE /api/specialists/me/services/service-1")).toHaveLength(1);
  expect(server.to("PUT /api/specialists/me/trades")[0]?.body).toEqual({ tradeIds: ["trade-1", "trade-2"] });
  expect(server.to("POST /api/specialists/me/services")).toEqual([]);
  expect(router.push).not.toHaveBeenCalled();
});

it("retries a catalog that did not load", async () => {
  const server = await open({ "GET /api/trades": fail(500) });

  const retry = await screen.findByRole("button", { name: "Try again" });
  server.routes["GET /api/trades"] = ok(trades);
  await fireEvent.press(retry);

  expect(await screen.findByRole("checkbox", { name: "Plumbing" })).toBeOnTheScreen();
});
