import { renderHook } from "@testing-library/react-native";
import * as ReactNative from "react-native";
import { useTheme, type Palette } from "../lib/theme";

function luminance(hex: string): number {
  if (!/^#[0-9a-f]{6}$/i.test(hex)) throw new Error(`Not an opaque colour: ${hex}`);
  const [red = 0, green = 0, blue = 0] = [1, 3, 5].map((start) => {
    const value = parseInt(hex.slice(start, start + 2), 16) / 255;
    return value <= 0.04045 ? value / 12.92 : ((value + 0.055) / 1.055) ** 2.4;
  });
  return 0.2126 * red + 0.7152 * green + 0.0722 * blue;
}

function contrast(text: string, fill: string): number {
  const [darker = 0, lighter = 0] = [luminance(text), luminance(fill)].sort((a, b) => a - b);
  return (lighter + 0.05) / (darker + 0.05);
}

// Which text sits on which fill. The brand mark and name are a logo, which WCAG exempts.
const pairs: Partial<Record<keyof Palette, readonly (keyof Palette)[]>> = {
  ink: ["bg", "surface", "tint", "border", "floating"],
  muted: ["bg", "surface", "tint", "border", "floating"],
  placeholder: ["bg", "surface", "tint", "floating"],
  accentText: ["bg", "surface", "tint", "floating"],
  error: ["bg", "surface", "floating"],
  tintText: ["tint"],
  tintMuted: ["tint"],
  onAccent: ["accentFill", "accentPressed"],
  disabledText: ["disabledBg"],
};

it.each(["light", "dark"] as const)("keeps every text colour at 4.5:1 or more in %s mode", async (scheme) => {
  jest.spyOn(ReactNative, "useColorScheme").mockReturnValue(scheme);
  const { result } = await renderHook(useTheme);
  const { color } = result.current;

  const tooFaint = Object.entries(pairs).flatMap(([text, fills]) =>
    fills.flatMap((fill) => {
      const ratio = contrast(color[text as keyof Palette], color[fill]);
      return ratio < 4.5 ? [`${text} on ${fill}: ${ratio.toFixed(2)}`] : [];
    }),
  );

  expect(result.current.scheme).toBe(scheme);
  expect(tooFaint).toEqual([]);
});
