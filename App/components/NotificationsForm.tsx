import { useState } from "react";
import { StyleSheet, Switch, Text, View } from "react-native";
import { useAction } from "../hooks/use-action";
import { useResource } from "../hooks/use-resource";
import { errorMessage } from "../lib/errors";
import { useTranslation } from "../lib/language";
import { notificationsApi, type CategoryPreference, type NotificationCategory } from "../lib/notifications-api";
import { useSession } from "../lib/session";
import { radius, space, typography, useStyles, type Theme } from "../lib/theme";
import { ErrorBanner } from "./ErrorBanner";
import { ErrorState } from "./ErrorState";
import { Heading } from "./Heading";
import { LoadingView } from "./LoadingView";
import { PrimaryButton } from "./PrimaryButton";
import { StepScreen } from "./StepScreen";

type Props = {
  step: { current: number; total: number } | null;
  submitLabel: string;
  onBack: () => void;
  onSaved: () => void;
};

const specialistCategories: readonly NotificationCategory[] = [
  "newjobrequests",
  "messages",
  "bookingupdates",
  "promotions",
];
const clientCategories = specialistCategories.filter((category) => category !== "newjobrequests");
const channels = ["push", "sound"] as const;

export function NotificationsForm({ step, submitLabel, onBack, onSaved }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const { user } = useSession();
  const { state, retry } = useResource(notificationsApi.get);
  const [changes, setChanges] = useState<Partial<Record<NotificationCategory, CategoryPreference>>>({});
  const { busy, error, run } = useAction();

  const categories = user?.role === "specialist" ? specialistCategories : clientCategories;
  const shown =
    state.status === "ready"
      ? categories.map(
          (category) =>
            changes[category] ??
            state.data.categories.find((item) => item.category === category) ?? { category, push: false, sound: false },
        )
      : [];

  function save() {
    void run(async () => {
      await notificationsApi.set(shown);
      onSaved();
    });
  }

  return (
    <StepScreen
      step={step}
      onBack={onBack}
      footer={
        <PrimaryButton label={submitLabel} onPress={save} loading={busy} disabled={state.status !== "ready"} />
      }
    >
      <Heading title={t("notifications.title")}>{t("notifications.subtitle")}</Heading>
      {state.status === "loading" ? <LoadingView /> : null}
      {state.status === "error" ? <ErrorState error={state.error} onRetry={retry} /> : null}
      {shown.map((preference) => {
        const name = t(`notifications.${preference.category}`);
        return (
          <View key={preference.category} style={styles.card}>
            <Text style={styles.title}>{name}</Text>
            {channels.map((channel) => (
              <View key={channel} style={styles.channel}>
                <Text style={styles.label}>{t(`notifications.${channel}`)}</Text>
                <Switch
                  accessibilityLabel={t(`notifications.${channel}For`, { category: name })}
                  value={preference[channel]}
                  onValueChange={(value) =>
                    setChanges((current) => ({
                      ...current,
                      [preference.category]: { ...preference, [channel]: value },
                    }))
                  }
                  trackColor={{ true: theme.color.accent, false: theme.color.tintBorder }}
                  thumbColor={theme.color.knob}
                />
              </View>
            ))}
          </View>
        );
      })}
      <ErrorBanner message={errorMessage(error, t)} />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    card: { gap: space[8], padding: space[16], borderRadius: radius.card, backgroundColor: color.surface },
    title: { ...typography.cardTitle, color: color.ink },
    channel: { flexDirection: "row", alignItems: "center", justifyContent: "space-between", gap: space[10] },
    label: { ...typography.body, color: color.muted },
  });
}
