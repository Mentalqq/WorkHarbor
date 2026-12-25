import { composePhone, nationalDigits } from "../lib/phone";

describe("phone", () => {
  it("drops formatting and leading zeros", () => {
    expect(nationalDigits(" 0(10) 123-45 67 ")).toBe("101234567");
  });

  it("composes an E.164 number", () => {
    expect(composePhone("+20", "010 1234 5678")).toBe("+201012345678");
  });

  it("composes an Arabic-Indic number, dropping its leading zero", () => {
    expect(composePhone("+20", "٠١٠ ١٢٣٤ ٥٦٧٨")).toBe("+201012345678");
  });

  it("rejects a number longer than E.164 allows", () => {
    expect(composePhone("+380", "1234567890123")).toBeNull();
  });

  it.each(["", "000", "abc"])("rejects a dial code with no number (%j)", (input) => {
    expect(composePhone("+20", input)).toBeNull();
  });

  it("rejects input without a dial code", () => {
    expect(composePhone("", "101234567")).toBeNull();
  });
});
