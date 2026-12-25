import { useMemo } from "react";
import { Pressable, StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { useTranslation } from "../lib/language";
import { size, space, typography, useTheme, type Theme } from "../lib/theme";
import { BrandMark } from "./BrandMark";
import { Icon } from "./Icon";

type Props = {
  step: { current: number; total: number } | null;
  onBack: () => void;
};

const HEADER_MARK_SIZE = 35;

export function StepHeader({ step, onBack }: Props) {
  const { t } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.top), [theme, insets.top]);

  return (
    <View style={styles.header}>
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={t("common.back")}
        hitSlop={space[12]}
        onPress={onBack}
        style={styles.back}
      >
        <Icon name="back" size={18} color={theme.color.ink} strokeWidth={2.25} />
        <Text style={styles.stepLabel}>
          {step ? t("step.counter", { current: step.current, total: step.total }) : t("common.back")}
        </Text>
      </Pressable>
      <BrandMark size={HEADER_MARK_SIZE} />
    </View>
  );
}

function createStyles(theme: Theme, insetTop: number) {
  const { color } = theme;
  return StyleSheet.create({
    header: {
      height: size.header + insetTop,
      paddingTop: insetTop,
      flexDirection: "row",
      alignItems: "center",
      justifyContent: "space-between",
      paddingHorizontal: space[20],
      backgroundColor: color.surface,
      borderBottomWidth: 1,
      borderBottomColor: color.border,
    },
    back: { flexDirection: "row", alignItems: "center", gap: space[10] },
    stepLabel: { ...typography.step, color: color.muted },
  });
}
