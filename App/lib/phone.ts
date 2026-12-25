import { asciiDigits } from "./digits";

const E164 = /^\+[1-9]\d{1,14}$/;

export function nationalDigits(input: string): string {
  return asciiDigits(input).replace(/^0+/, "");
}

export function composePhone(dial: string, input: string): string | null {
  const phone = `${dial}${nationalDigits(input)}`;
  return E164.test(phone) ? phone : null;
}
