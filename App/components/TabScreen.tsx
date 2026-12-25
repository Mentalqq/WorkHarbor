import { useMemo, type ReactNode } from "react";
import { ScrollView, StyleSheet, Text } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { space, typography, useTheme, type Theme } from "../lib/theme";

export function TabScreen({ title, children }: { title: string; children: ReactNode }) {
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.top), [theme, insets.top]);

  return (
    <ScrollView style={styles.root} contentContainerStyle={styles.content} keyboardShouldPersistTaps="handled">
      <Text accessibilityRole="header" style={styles.title}>
        {title}
      </Text>
      {children}
    </ScrollView>
  );
}

function createStyles(theme: Theme, insetTop: number) {
  return StyleSheet.create({
    root: { flex: 1, backgroundColor: theme.color.bg },
    content: {
      flexGrow: 1,
      paddingHorizontal: space[20],
      paddingTop: insetTop + space[20],
      paddingBottom: space[28],
      gap: space[14],
    },
    title: { ...typography.display, color: theme.color.ink },
  });
}
