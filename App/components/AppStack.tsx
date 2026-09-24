import { Stack } from "expo-router";
import { StyleSheet } from "react-native";
import { useStyles, type Theme } from "../lib/theme";

export function AppStack() {
  const { styles } = useStyles(createStyles);
  return <Stack screenOptions={{ headerShown: false, contentStyle: styles.content }} />;
}

function createStyles(theme: Theme) {
  return StyleSheet.create({ content: { backgroundColor: theme.color.bg } });
}
