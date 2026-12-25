import { ActivityIndicator, StyleSheet, View } from "react-native";
import { useTranslation } from "../lib/language";
import { space, useStyles, type Theme } from "../lib/theme";

export function LoadingView() {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);

  return (
    <View style={styles.container}>
      <ActivityIndicator accessibilityLabel={t("common.loading")} color={theme.color.accentText} />
    </View>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    container: { flexGrow: 1, alignItems: "center", justifyContent: "center", padding: space[24], backgroundColor: theme.color.bg },
  });
}
