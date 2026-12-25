import { Pressable, StyleSheet, Text, View } from "react-native";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon } from "./Icon";

type Props = { label: string; checked: boolean; onPress: () => void; disabled?: boolean };

export function ChoiceRow({ label, checked, onPress, disabled = false }: Props) {
  const { theme, styles } = useStyles(createStyles);

  return (
    <Pressable
      accessibilityRole="checkbox"
      accessibilityState={{ checked, disabled }}
      disabled={disabled}
      onPress={onPress}
      style={[styles.row, checked && styles.rowChecked]}
    >
      <View style={styles.texts}>
        <Text style={[styles.label, disabled && styles.labelDisabled]}>{label}</Text>
      </View>
      <View style={[styles.box, checked && styles.boxChecked]}>
        {checked ? <Icon name="check" size={13} color={theme.color.onAccent} strokeWidth={3} /> : null}
      </View>
    </Pressable>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    row: {
      minHeight: size.control,
      flexDirection: "row",
      alignItems: "center",
      gap: space[12],
      paddingHorizontal: space[16],
      paddingVertical: space[10],
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: "transparent",
      backgroundColor: color.surface,
    },
    rowChecked: { backgroundColor: color.tint, borderColor: color.accent },
    texts: { flex: 1, minWidth: 0 },
    label: { ...typography.input, color: color.ink },
    labelDisabled: { color: color.placeholder },
    box: {
      width: size.checkBadge,
      height: size.checkBadge,
      borderRadius: radius.pill,
      borderWidth: 1.5,
      borderColor: color.muted,
      alignItems: "center",
      justifyContent: "center",
    },
    boxChecked: { backgroundColor: color.accent, borderColor: color.accent },
  });
}
