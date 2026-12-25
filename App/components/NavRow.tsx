import { Pressable, StyleSheet, Text, View } from "react-native";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon, type IconName } from "./Icon";

type Props = { icon: IconName; title: string; value?: string; onPress: () => void };

export function NavRow({ icon, title, value, onPress }: Props) {
  const { theme, styles } = useStyles(createStyles);

  return (
    <Pressable accessibilityRole="button" onPress={onPress} style={({ pressed }) => [styles.row, pressed && styles.pressed]}>
      <Icon name={icon} size={18} color={theme.color.ink} />
      <View style={styles.texts}>
        <Text style={styles.title}>{title}</Text>
      </View>
      {value ? <Text style={styles.value}>{value}</Text> : null}
      <Icon name="chevronRight" size={16} color={theme.color.placeholder} />
    </Pressable>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    row: {
      minHeight: size.optionRow,
      flexDirection: "row",
      alignItems: "center",
      gap: space[12],
      paddingHorizontal: space[16],
      borderRadius: radius.card,
      backgroundColor: color.surface,
    },
    pressed: { backgroundColor: color.border },
    texts: { flex: 1, minWidth: 0 },
    title: { ...typography.cardTitle, color: color.ink },
    value: { ...typography.cardSubtitle, color: color.muted },
  });
}
