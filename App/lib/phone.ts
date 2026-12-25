import { asciiDigits } from "./digits";

const E164 = /^\+[1-9]\d{1,14}$/;

export function nationalDigits(input: string): string {
  return asciiDigits(input).replace(/^0+/, "");
}

export function composePhone(dial: string, input: string): string | null {
  const national = nationalDigits(input);
  const phone = `${dial}${national}`;
  // A dial code alone also matches E164.
  return national && E164.test(phone) ? phone : null;
}
