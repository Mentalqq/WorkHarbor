const ARABIC_DIGITS = /[\u0660-\u0669\u06f0-\u06f9]/g;

// Both Arabic digit blocks start on a multiple of 16, so the low four bits are the digit's value.
export function latinDigits(input: string): string {
  return input.replace(ARABIC_DIGITS, (digit) => String(digit.charCodeAt(0) & 0xf));
}

export function asciiDigits(input: string): string {
  return latinDigits(input).replace(/\D/g, "");
}
