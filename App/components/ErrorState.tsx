import type { ReactNode } from "react";
import { StyleSheet, View } from "react-native";
import { errorMessage } from "../lib/errors";
import { useTranslation } from "../lib/language";
import { space, useStyles, type Theme } from "../lib/theme";
import { ErrorBanner } from "./ErrorBanner";
import { SecondaryButton } from "./SecondaryButton";

type Props = { error: unknown; onRetry: () => void; message?: string; children?: ReactNode };

export function ErrorState({ error, onRetry, message, children }: Props) {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);

  return (
    <View style={styles.container}>
      <ErrorBanner message={message ?? errorMessage(error, t)} />
      <SecondaryButton label={t("common.retry")} onPress={onRetry} />
      {children}
    </View>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    container: { flexGrow: 1, justifyContent: "center", gap: space[12], padding: space[24], backgroundColor: theme.color.bg },
  });
}
