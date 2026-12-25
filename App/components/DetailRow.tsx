import { StyleSheet, Text, View } from "react-native";
import { ContentText } from "./ContentText";
import { space, typography, useStyles, type Theme } from "../lib/theme";

export function DetailRow({ label, value }: { label: string; value: string }) {
  const { styles } = useStyles(createStyles);
  return (
    <View style={styles.row}>
      <Text style={styles.label}>{label}</Text>
      <ContentText style={styles.value}>{value}</ContentText>
    </View>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    row: { gap: space[4] },
    label: { ...typography.label, color: theme.color.muted },
    value: { ...typography.input, color: theme.color.ink },
  });
}
