import { ActivityIndicator, Pressable, StyleSheet, Text } from "react-native";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon } from "./Icon";

type Props = {
  label: string;
  onPress: () => void;
  disabled?: boolean;
  loading?: boolean;
};

export function PrimaryButton({ label, onPress, disabled = false, loading = false }: Props) {
  const { theme, styles } = useStyles(createStyles);
  const inactive = disabled || loading;
  const contentColor = disabled ? theme.color.disabledText : theme.color.onAccent;

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityState={{ disabled: inactive, busy: loading }}
      disabled={inactive}
      onPress={onPress}
      style={({ pressed }) => [styles.button, disabled && styles.disabled, pressed && styles.pressed]}
    >
      <Text style={[styles.label, disabled && styles.labelDisabled]}>{label}</Text>
      {loading ? (
        <ActivityIndicator color={contentColor} />
      ) : (
        <Icon name="chevronRight" size={18} color={contentColor} strokeWidth={2} />
      )}
    </Pressable>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    button: {
      height: size.controlTall,
      borderRadius: radius.control,
      backgroundColor: color.accentFill,
      flexDirection: "row",
      alignItems: "center",
      justifyContent: "center",
      gap: space[8],
    },
    pressed: { backgroundColor: color.accentPressed },
    disabled: { backgroundColor: color.disabledBg },
    label: { ...typography.button, color: color.onAccent },
    labelDisabled: { color: color.disabledText },
  });
}
