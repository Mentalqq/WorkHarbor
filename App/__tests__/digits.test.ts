import { asciiDigits } from "../lib/digits";

describe("asciiDigits", () => {
  it.each([
    ["Arabic-Indic", "٠١٢٣٤٥٦٧٨٩", "0123456789"],
    ["Eastern Arabic", "۰۱۲۳۴۵۶۷۸۹", "0123456789"],
    ["mixed with ASCII, spaces and punctuation", "+20 (١٠) 12-۳۴.٥،٦", "2010123456"],
    ["no digits", "abc ٫٬", ""],
  ])("converts %s", (_name, input, expected) => {
    expect(asciiDigits(input)).toBe(expected);
  });
});
