import { useMemo } from "react";
import { useColorScheme } from "react-native";

export type Palette = {
  bg: string;
  surface: string;
  border: string;
  ink: string;
  muted: string;
  placeholder: string;
  accent: string;
  accentPressed: string;
  accentText: string;
  onAccent: string;
  tint: string;
  tintText: string;
  tintMuted: string;
  tintIcon: string;
  tintBorder: string;
  brand: string;
  disabledBg: string;
  disabledText: string;
  cardIconBg: string;
  selectedIconBg: string;
  // The fill for `onAccent` text: `accent` is too pale for it in light mode.
  accentFill: string;
  badgeBg: string;
  knob: string;
  knobOff: string;
  error: string;
  scrim: string;
  floating: string;
  shadow: string;
};

const light: Palette = {
  bg: "#faf8f5",
  surface: "#f4f1ed",
  border: "#e7e4e0",
  ink: "#131319",
  muted: "#54555b",
  placeholder: "#6b6c72",
  accent: "#6f7dd9",
  accentPressed: "#383da8",
  accentText: "#4449c6",
  onAccent: "#ffffff",
  tint: "#eef1ff",
  tintText: "#33379b",
  tintMuted: "#535eb8",
  tintIcon: "#515bc3",
  tintBorder: "#d8ddf3",
  brand: "#ef852e",
  disabledBg: "#e0ddda",
  disabledText: "#393a40",
  cardIconBg: "#ffffff",
  selectedIconBg: "rgba(255,255,255,0.2)",
  accentFill: "#4449c6",
  badgeBg: "#ffffff",
  knob: "#ffffff",
  knobOff: "#ffffff",
  error: "#c92f33",
  scrim: "rgba(0,0,0,0.4)",
  floating: "#ffffff",
  shadow: "rgba(20,20,19,0.14)",
};

const dark: Palette = {
  bg: "#0a0b10",
  surface: "#1e1f27",
  border: "#272831",
  ink: "#f3f1ef",
  muted: "#9d9ea5",
  placeholder: "#8e8f95",
  accent: "#454ead",
  accentPressed: "#393f9d",
  accentText: "#8a9bff",
  onAccent: "#ffffff",
  tint: "#1d223c",
  tintText: "#9eafff",
  tintMuted: "#8998e9",
  tintIcon: "#8998e9",
  tintBorder: "#2f3557",
  brand: "#ef852e",
  disabledBg: "#1e1f27",
  disabledText: "#bcbdc4",
  cardIconBg: "#0a0b10",
  selectedIconBg: "rgba(21,18,15,0.18)",
  accentFill: "#454ead",
  badgeBg: "#ffffff",
  knob: "#1e1f27",
  knobOff: "#9d9ea5",
  error: "#f97770",
  scrim: "rgba(0,0,0,0.6)",
  floating: "#1e1f27",
  shadow: "rgba(0,0,0,0.32)",
};

export const space = {
  4: 4,
  6: 6,
  8: 8,
  10: 10,
  12: 12,
  14: 14,
  16: 16,
  18: 18,
  20: 20,
  24: 24,
  28: 28,
  40: 40,
} as const;

export const radius = { control: 14, card: 16, sheet: 20, bottomSheet: 24, pill: 999 } as const;

export const size = {
  controlTall: 52,
  control: 48,
  header: 56,
  iconTile: 44,
  otpBox: 52,
  pill: 34,
  optionRow: 56,
  checkBadge: 22,
  grabberWidth: 36,
  grabberHeight: 4,
  photo: 88,
  avatar: 96,
  photoRemove: 28,
  textArea: 120,
  priceInput: 110,
  timeList: 200,
  timeOption: 40,
  emptyIcon: 40,
  dot: 10,
  dayCell: 64,
  tabBar: 64,
} as const;

export const fonts = {
  regular: "Manrope_400Regular",
  medium: "Manrope_500Medium",
  semibold: "Manrope_600SemiBold",
  bold: "Manrope_700Bold",
  extrabold: "Manrope_800ExtraBold",
} as const;

export type Theme = { scheme: "light" | "dark"; color: Palette };

const themes: Record<Theme["scheme"], Theme> = {
  light: { scheme: "light", color: light },
  dark: { scheme: "dark", color: dark },
};

export function useTheme(): Theme {
  return useColorScheme() === "dark" ? themes.dark : themes.light;
}

// The factory must be a module-level function: an inline one changes every render and defeats the memo.
export function useStyles<T>(createStyles: (theme: Theme) => T): { theme: Theme; styles: T } {
  const theme = useTheme();
  const styles = useMemo(() => createStyles(theme), [createStyles, theme]);
  return { theme, styles };
}

export const typography = {
  display: { fontFamily: fonts.extrabold, fontSize: 27, lineHeight: 34, letterSpacing: -0.27 },
  title: { fontFamily: fonts.extrabold, fontSize: 21, letterSpacing: -0.21 },
  lead: { fontFamily: fonts.regular, fontSize: 15.5, lineHeight: 24 },
  body: { fontFamily: fonts.regular, fontSize: 14, lineHeight: 21 },
  bodyBold: { fontFamily: fonts.bold, fontSize: 14, lineHeight: 21 },
  label: { fontFamily: fonts.bold, fontSize: 12.5 },
  tabLabel: { fontFamily: fonts.bold, fontSize: 10, lineHeight: 16 },
  input: { fontFamily: fonts.semibold, fontSize: 15 },
  inputCompact: { fontFamily: fonts.medium, fontSize: 14.5 },
  dial: { fontFamily: fonts.bold, fontSize: 14.5 },
  button: { fontFamily: fonts.bold, fontSize: 15 },
  providerButton: { fontFamily: fonts.semibold, fontSize: 15 },
  step: { fontFamily: fonts.bold, fontSize: 13 },
  cardTitle: { fontFamily: fonts.bold, fontSize: 15 },
  cardSubtitle: { fontFamily: fonts.regular, fontSize: 12.5 },
  footnote: { fontFamily: fonts.regular, fontSize: 11.5, lineHeight: 17 },
  legal: { fontFamily: fonts.regular, fontSize: 12, lineHeight: 18 },
  otp: { fontFamily: fonts.extrabold, fontSize: 19 },
  toggleTitle: { fontFamily: fonts.bold, fontSize: 13.5 },
} as const;
