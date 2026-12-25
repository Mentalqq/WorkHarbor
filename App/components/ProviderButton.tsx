import type { ReactNode } from "react";
import { ActivityIndicator, Pressable, StyleSheet, Text, View } from "react-native";
import { fonts, radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon } from "./Icon";

export type ProviderButtonState = "idle" | "busy" | "done";

type Props = {
  label: string;
  leading: ReactNode;
  state: ProviderButtonState;
  disabled: boolean;
  onPress: () => void;
};

export function ProviderButton({ label, leading, state, disabled, onPress }: Props) {
  const { theme, styles } = useStyles(createStyles);

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityState={{ disabled, busy: state === "busy" }}
      disabled={disabled}
      onPress={onPress}
      style={({ pressed }) => [styles.button, pressed && styles.pressed]}
    >
      <View style={styles.leading}>{leading}</View>
      <Text style={[styles.label, state === "done" && styles.labelDone]}>{label}</Text>
      {state === "busy" ? <ActivityIndicator color={theme.color.placeholder} /> : null}
      {state === "done" ? <Icon name="checkCircle" size={16} color={theme.color.accentText} /> : null}
      {state === "idle" ? <Icon name="chevronRight" size={16} color={theme.color.placeholder} /> : null}
    </Pressable>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    button: {
      height: size.controlTall,
      borderRadius: radius.control,
      backgroundColor: color.surface,
      flexDirection: "row",
      alignItems: "center",
      gap: space[12],
      paddingHorizontal: space[18],
    },
    pressed: { backgroundColor: color.border },
    leading: { width: 20, alignItems: "center" },
    label: { ...typography.providerButton, flex: 1, color: color.ink },
    labelDone: { fontFamily: fonts.bold },
  });
}
