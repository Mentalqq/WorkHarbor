import { formatMoney } from "../lib/money";
import { parsePrice, priceInput } from "../lib/price";

const plain = (text: string) => text.replace(/[\u2066\u2069]/g, "").replace(/\u00a0/g, " ");

it.each([
  [150, "en", "150 EGP"],
  [1250.5, "en", "1,250.50 EGP"],
  [99.9, "ar", "99.90 EGP"],
] as const)("formats %s in %s", (amount, language, expected) => {
  expect(plain(formatMoney(amount, "EGP", language))).toBe(expected);
});

it("isolates the amount so it keeps its order in right-to-left text", () => {
  expect(formatMoney(5, "EGP", "ar")).toMatch(/^\u2066.*\u2069$/);
});

it.each([
  ["150", 150],
  [" 150,75 ", 150.75],
  ["١٥٠٫٥", 150.5],
  ["9999999.99", 9999999.99],
  ["10000000", null],
  ["0", null],
  ["1.234", null],
  ["-3", null],
  ["", null],
])("reads %j as %s", (input, expected) => {
  expect(parsePrice(input)).toBe(expected);
});

it("writes a price the way it can be read back", () => {
  expect([priceInput(850), priceInput(850.5)]).toEqual(["850", "850.50"]);
});
