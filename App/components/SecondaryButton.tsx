import { ActivityIndicator, Pressable, StyleSheet, Text } from "react-native";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";

type Props = { label: string; onPress: () => void; loading?: boolean; disabled?: boolean };

export function SecondaryButton({ label, onPress, loading = false, disabled = false }: Props) {
  const { theme, styles } = useStyles(createStyles);
  const inactive = disabled || loading;

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityState={{ disabled: inactive, busy: loading }}
      disabled={inactive}
      onPress={onPress}
      style={({ pressed }) => [styles.button, pressed && styles.pressed]}
    >
      {loading ? <ActivityIndicator color={theme.color.accentText} /> : null}
      <Text style={[styles.label, disabled && styles.labelDisabled]}>{label}</Text>
    </Pressable>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    button: {
      minHeight: size.control,
      flexDirection: "row",
      alignItems: "center",
      justifyContent: "center",
      gap: space[8],
      paddingHorizontal: space[16],
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: color.border,
    },
    pressed: { backgroundColor: color.surface },
    label: { ...typography.button, color: color.accentText },
    labelDisabled: { color: color.placeholder },
  });
}
