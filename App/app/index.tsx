import { Redirect } from "expo-router";
import { ActivityIndicator, StyleSheet, View } from "react-native";
import { destinationFor, useSession } from "../lib/session";
import { useStyles, type Theme } from "../lib/theme";

export default function Index() {
  const { status, user } = useSession();
  const { theme, styles } = useStyles(createStyles);

  if (status === "loading" || status === "unreachable") {
    return (
      <View style={styles.container}>
        <ActivityIndicator color={theme.color.accent} />
      </View>
    );
  }

  return <Redirect href={destinationFor(user)} />;
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    container: { flex: 1, alignItems: "center", justifyContent: "center", backgroundColor: theme.color.bg },
  });
}
