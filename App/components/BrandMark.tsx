import { useMemo } from "react";
import { StyleSheet, Text, View } from "react-native";
import { brand } from "../lib/brand";
import { fonts, useTheme, type Theme } from "../lib/theme";

const MARK_RADIUS_RATIO = 0.28;
const MARK_FONT_RATIO = 0.55;

export function BrandMark({ size }: { size: number }) {
  const theme = useTheme();
  const styles = useMemo(() => createStyles(theme, size), [theme, size]);

  return (
    <View style={styles.mark}>
      <Text style={styles.initial}>{brand.markInitial}</Text>
    </View>
  );
}

function createStyles(theme: Theme, size: number) {
  return StyleSheet.create({
    mark: {
      width: size,
      height: size,
      borderRadius: size * MARK_RADIUS_RATIO,
      backgroundColor: theme.color.brand,
      alignItems: "center",
      justifyContent: "center",
    },
    initial: { fontFamily: fonts.extrabold, fontSize: size * MARK_FONT_RATIO, color: theme.color.onAccent },
  });
}
