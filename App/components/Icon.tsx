import { StyleSheet } from "react-native";
import Svg, { Path } from "react-native-svg";
import { useTranslation } from "../lib/language";

const paths = {
  back: ["M15 6l-6 6 6 6"],
  chevronRight: ["M9 6l6 6-6 6"],
  chevronDown: ["M6 9l6 6 6-6"],
  check: ["M5 13l4 4L19 7"],
  checkCircle: ["M3 12a9 9 0 1 0 18 0a9 9 0 1 0 -18 0", "M9 12l2 2 4-4"],
  globe: [
    "M3 12a9 9 0 1 0 18 0a9 9 0 1 0 -18 0",
    "M3 12h18",
    "M12 3c2.6 2.6 3.9 5.6 3.9 9s-1.3 6.4-3.9 9c-2.6-2.6-3.9-5.6-3.9-9S9.4 5.6 12 3z",
  ],
  home: ["M4 11l8-7 8 7", "M6 10v9a1 1 0 001 1h10a1 1 0 001-1v-9"],
  briefcase: ["M5 8h14a2 2 0 0 1 2 2v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-7a2 2 0 0 1 2-2z", "M8 8V6a2 2 0 012-2h4a2 2 0 012 2v2", "M3 13h18"],
  phone: ["M6.6 3.5h3l1.6 4.1-2 1.4a13 13 0 006 6l1.4-2 4.1 1.6v3a2 2 0 01-2.2 2A17.5 17.5 0 014.6 5.7a2 2 0 012-2.2z"],
  pin: ["M12 21s-7-6.1-7-11a7 7 0 0114 0c0 4.9-7 11-7 11z", "M9.5 10a2.5 2.5 0 1 0 5 0a2.5 2.5 0 1 0 -5 0"],
  search: ["M4 11a7 7 0 1 0 14 0a7 7 0 1 0 -14 0", "M21 21l-4.3-4.3"],
  edit: ["M4 20h4L19 9l-4-4L4 16v4z", "M13.5 6.5l4 4"],
  clock: ["M3 12a9 9 0 1 0 18 0a9 9 0 1 0 -18 0", "M12 7v5l3 2"],
  lock: ["M7 11h10a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2z", "M8 11V7a4 4 0 018 0v4"],
  calendar: ["M5 5h14a2 2 0 0 1 2 2v12a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2z", "M3 10h18", "M8 3v4", "M16 3v4"],
  chat: ["M4 5h16v11H9l-5 4V5z"],
  settings: ["M4 7h9", "M17 7h3", "M4 17h3", "M11 17h9", "M13 7a2 2 0 1 0 4 0a2 2 0 1 0 -4 0", "M7 17a2 2 0 1 0 4 0a2 2 0 1 0 -4 0"],
  user: ["M8 8a4 4 0 1 0 8 0a4 4 0 1 0 -8 0", "M4 21a8 8 0 0116 0"],
  bell: ["M6 16V11a6 6 0 0112 0v5l2 2H4l2-2z", "M10 21h4"],
  card: ["M5 6h14a2 2 0 0 1 2 2v8a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2z", "M3 10h18"],
  plus: ["M12 5v14", "M5 12h14"],
  close: ["M6 6l12 12", "M18 6L6 18"],
  heart: ["M12 20s-8-4.9-8-11a4.5 4.5 0 018-2.8A4.5 4.5 0 0120 9c0 6.1-8 11-8 11z"],
} as const;

export type IconName = keyof typeof paths;

const mirroredInRtl: readonly IconName[] = ["back", "chevronRight"];

type Props = { name: IconName; size: number; color: string; strokeWidth?: number; filled?: boolean };

export function Icon({ name, size, color, strokeWidth = 1.75, filled = false }: Props) {
  const { isRtl } = useTranslation();
  const mirrored = isRtl && mirroredInRtl.includes(name);

  return (
    <Svg width={size} height={size} viewBox="0 0 24 24" fill="none" style={mirrored ? styles.mirrored : undefined}>
      {paths[name].map((d) => (
        <Path key={d} d={d} fill={filled ? color : "none"} stroke={color} strokeWidth={strokeWidth} strokeLinecap="round" strokeLinejoin="round" />
      ))}
    </Svg>
  );
}

const styles = StyleSheet.create({
  mirrored: { transform: [{ scaleX: -1 }] },
});
