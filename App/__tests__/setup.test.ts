import { arabicCatalogNames } from "../lib/catalog-names";
import { parsePrice } from "../lib/price";
import { serviceChanges } from "../lib/service-changes";
import { resumeStep } from "../lib/setup-steps";
import { profile } from "../test-support/specialist-fixtures";
import seed from "../../Specialists/WorkHarbor.Specialists.Infrastructure/Seed/trades.json";

const done = { name: true, description: true, services: true, availability: true, payMethods: true };

it.each([
  ["about", { ...done, name: false }],
  ["about", { ...done, description: false, services: false }],
  ["services", { ...done, services: false, payMethods: false }],
  ["payments", { ...done, payMethods: false }],
  ["hours", { ...done, availability: false }],
  ["publish", done],
])("resumes at %s", (step, steps) => {
  expect(resumeStep(steps)).toBe(step);
});

it.each([
  ["150", 150],
  [" 12.50 ", 12.5],
  ["12,5", 12.5],
  ["\u0661\u0662\u066b\u0665", 12.5],
  ["\u06f9\u06f9", 99],
  ["0", null],
  ["1,000", null],
  ["12.345", null],
  ["-5", null],
  ["10000000", null],
  ["", null],
])("parses the price %j as %s", (input, price) => {
  expect(parsePrice(input)).toBe(price);
});

it("plans only the service calls that change something", () => {
  const changes = serviceChanges(
    profile({
      trades: ["plumbing"],
      services: [
        { id: "s1", catalogServiceId: "kept", tradeId: "plumbing", price: 100 },
        { id: "s2", catalogServiceId: "dropped", tradeId: "plumbing", price: 50 },
      ],
    }),
    ["electrical"],
    [
      { catalogServiceId: "kept", price: 120 },
      { catalogServiceId: "new", price: 70 },
    ],
  );

  expect(changes).toEqual({
    remove: ["s2"],
    tradeIds: ["electrical"],
    add: [{ catalogServiceId: "new", price: 70 }],
    reprice: [{ serviceId: "s1", price: 120 }],
  });
});

it("has an Arabic name for every seeded trade and service", () => {
  const keys = seed.trades.flatMap((trade) => [trade.key, ...trade.services.map((service) => service.key)]);

  expect(keys.filter((key) => !arabicCatalogNames[key])).toEqual([]);
});
