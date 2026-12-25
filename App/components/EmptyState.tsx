import { StyleSheet, Text, View } from "react-native";
import { size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon, type IconName } from "./Icon";

type Props = { icon: IconName; title: string; message: string };

export function EmptyState({ icon, title, message }: Props) {
  const { theme, styles } = useStyles(createStyles);

  return (
    <View style={styles.container}>
      <Icon name={icon} size={size.emptyIcon} color={theme.color.placeholder} />
      <Text accessibilityRole="header" style={styles.title}>
        {title}
      </Text>
      <Text style={styles.message}>{message}</Text>
    </View>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    container: { flexGrow: 1, alignItems: "center", justifyContent: "center", gap: space[10], padding: space[24] },
    title: { ...typography.cardTitle, color: theme.color.ink, textAlign: "center" },
    message: { ...typography.body, color: theme.color.muted, textAlign: "center" },
  });
}
