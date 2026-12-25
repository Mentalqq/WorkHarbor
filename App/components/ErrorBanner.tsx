import { StyleSheet, Text } from "react-native";
import { radius, space, typography, useStyles, type Theme } from "../lib/theme";

export function ErrorBanner({ message }: { message: string | null }) {
  const { styles } = useStyles(createStyles);
  if (!message) return null;
  return (
    <Text accessibilityRole="alert" style={styles.banner}>
      {message}
    </Text>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    banner: {
      ...typography.body,
      color: theme.color.error,
      borderWidth: 1,
      borderColor: theme.color.error,
      borderRadius: radius.control,
      paddingVertical: space[10],
      paddingHorizontal: space[14],
    },
  });
}
