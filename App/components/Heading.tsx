import type { ReactNode } from "react";
import { StyleSheet, Text, View } from "react-native";
import { space, typography, useStyles, type Theme } from "../lib/theme";

type Props = { title: string; children?: ReactNode };

export function Heading({ title, children }: Props) {
  const { styles } = useStyles(createStyles);
  return (
    <View style={styles.container}>
      <Text accessibilityRole="header" style={styles.title}>
        {title}
      </Text>
      {children ? <Text style={styles.subtitle}>{children}</Text> : null}
    </View>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    container: { gap: space[8] },
    title: { ...typography.title, color: theme.color.ink },
    subtitle: { ...typography.body, color: theme.color.muted },
  });
}
