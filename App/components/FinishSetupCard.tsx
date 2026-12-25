import { router } from "expo-router";
import { StyleSheet, Text, View } from "react-native";
import { useTranslation } from "../lib/language";
import { useSpecialist } from "../lib/specialist";
import { radius, space, typography, useStyles, type Theme } from "../lib/theme";
import { ErrorState } from "./ErrorState";
import { LoadingView } from "./LoadingView";
import { PrimaryButton } from "./PrimaryButton";

export function FinishSetupCard() {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { state, reload } = useSpecialist();

  if (state.status === "loading") return <LoadingView />;
  if (state.status === "error") return <ErrorState error={state.error} onRetry={reload} />;
  if (state.status === "ready" && state.profile.status === "live") return null;

  return (
    <View style={styles.card}>
      <Text style={styles.title}>{t("finish.title")}</Text>
      <Text style={styles.message}>{t("finish.message")}</Text>
      <PrimaryButton label={t("finish.action")} onPress={() => router.push("/setup")} />
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    card: { gap: space[10], padding: space[18], borderRadius: radius.card, backgroundColor: color.tint },
    title: { ...typography.cardTitle, color: color.tintText },
    message: { ...typography.body, color: color.tintMuted },
  });
}
