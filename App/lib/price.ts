import { latinDigits } from "./digits";

// Mirrors SpecialistServiceEntity.MaxPrice.
const MAX_PRICE = 9_999_999.99;

export function parsePrice(input: string): number | null {
  const normalized = latinDigits(input.trim()).replace(/[,\u066b]/, ".");
  if (!/^\d+(\.\d{1,2})?$/.test(normalized)) return null;
  const price = Number(normalized);
  return price > 0 && price <= MAX_PRICE ? price : null;
}

// What an input starts with: "850", "850.50".
export function priceInput(price: number): string {
  return Number.isInteger(price) ? String(price) : price.toFixed(2);
}
