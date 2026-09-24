import type { ReactNode } from "react";
import { StyleSheet, View } from "react-native";
import { useTranslation } from "../lib/language";

// A Modal is a separate native root and does not inherit the app's layout direction, so each one wraps its content.
export function DirectionView({ children }: { children: ReactNode }) {
  const { isRtl } = useTranslation();
  return <View style={isRtl ? styles.rtl : styles.ltr}>{children}</View>;
}

const styles = StyleSheet.create({
  ltr: { flex: 1, direction: "ltr" },
  rtl: { flex: 1, direction: "rtl" },
});
