import { StyleSheet, Text, View } from "react-native";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon } from "./Icon";

type Props = { label: string; value: string; error?: string | null };

export function LockedField({ label, value, error }: Props) {
  const { theme, styles } = useStyles(createStyles);

  return (
    <View style={styles.field}>
      <Text style={styles.label}>{label}</Text>
      <View style={[styles.box, Boolean(error) && styles.boxError]}>
        <Text numberOfLines={1} style={styles.value}>
          {value}
        </Text>
        <Icon name="lock" size={16} color={theme.color.placeholder} strokeWidth={1.9} />
      </View>
      {error ? <Text style={styles.error}>{error}</Text> : null}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    field: { gap: space[6] },
    label: { ...typography.label, color: color.muted },
    box: {
      height: size.control,
      flexDirection: "row",
      alignItems: "center",
      justifyContent: "space-between",
      gap: space[10],
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: "transparent",
      backgroundColor: color.surface,
      paddingHorizontal: space[16],
    },
    boxError: { borderColor: color.error },
    value: { ...typography.inputCompact, flexShrink: 1, minWidth: 0, color: color.muted },
    error: { ...typography.footnote, color: color.error },
  });
}
