import { StyleSheet, Text, View } from "react-native";
import { useBookingForm } from "../../hooks/use-booking-form";
import { usePullToRefresh } from "../../hooks/use-pull-to-refresh";
import { catalogName } from "../../lib/catalog-names";
import { differsFromDevice } from "../../lib/dates";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { leaveScreen } from "../../lib/leave-screen";
import { formatMoney } from "../../lib/money";
import type { PublicProfile } from "../../lib/search-api";
import { useSession } from "../../lib/session";
import { space, typography, useStyles, type Theme } from "../../lib/theme";
import { ChoiceRow } from "../ChoiceRow";
import { ErrorBanner } from "../ErrorBanner";
import { ErrorState } from "../ErrorState";
import { Heading } from "../Heading";
import { LoadingView } from "../LoadingView";
import { PrimaryButton } from "../PrimaryButton";
import { SecondaryButton } from "../SecondaryButton";
import { StepScreen } from "../StepScreen";
import { TextField } from "../TextField";
import { DayStrip } from "./DayStrip";
import { TimeGrid } from "./TimeGrid";

const MAX_NOTE_LENGTH = 500;

export function BookingForm({ profile }: { profile: PublicProfile }) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { user } = useSession();
  const form = useBookingForm(profile);
  const refreshControl = usePullToRefresh(form.times.refresh);
  const { state } = form.times;

  return (
    <StepScreen
      step={null}
      onBack={() => leaveScreen(user)}
      refreshControl={refreshControl}
      footer={
        <PrimaryButton label={t("book.send")} onPress={form.submit} loading={form.busy} disabled={!form.canSubmit} />
      }
    >
      <Heading title={t("book.title")}>{profile.fullName ?? t("specialist.unnamed")}</Heading>

      <Text style={styles.label}>{t("book.service")}</Text>
      {profile.services.map((service) => (
        <ChoiceRow
          key={service.id}
          label={`${catalogName(language, service.key, service.name)} · ${formatMoney(service.price, profile.currencyCode, language)}`}
          checked={form.serviceId === service.id}
          onPress={() => form.setServiceId(service.id)}
        />
      ))}

      <Text style={styles.label}>{t("book.day")}</Text>
      <View style={styles.weeks}>
        <SecondaryButton label={t("book.earlier")} onPress={() => form.earlier?.()} disabled={!form.earlier} />
        <SecondaryButton label={t("book.later")} onPress={() => form.later?.()} disabled={!form.later} />
      </View>
      {state.status === "loading" ? <LoadingView /> : null}
      {state.status === "error" ? <ErrorState error={state.error} onRetry={form.times.retry} /> : null}
      {state.status === "ready" && form.day ? (
        <>
          <DayStrip
            days={form.days.map((day) => ({ key: day.key, free: day.slots.length > 0 }))}
            selected={form.day.key}
            onSelect={form.selectDay}
          />
          <Text style={styles.label}>{t("book.time")}</Text>
          {differsFromDevice(profile.timeZoneId, `${form.day.key}T12:00:00Z`) ? (
            <Text style={styles.note}>{t("setup.hours.timeZone", { zone: profile.timeZoneId })}</Text>
          ) : null}
          {form.day.slots.length === 0 ? <Text style={styles.note}>{t("book.noTimes")}</Text> : null}
          <TimeGrid
            slots={form.day.slots}
            timeZone={profile.timeZoneId}
            selected={form.startsAt}
            onSelect={form.selectStart}
          />
          <ErrorBanner message={errorMessage(state.refreshError, t)} />
        </>
      ) : null}

      <TextField
        label={t("book.note")}
        value={form.note}
        onChangeText={form.setNote}
        placeholder={t("book.notePlaceholder")}
        maxLength={MAX_NOTE_LENGTH}
        multiline
      />
      <Text style={styles.note}>{t("book.nothingCharged")}</Text>
      <ErrorBanner message={form.problem ? t(`book.${form.problem}`) : errorMessage(form.error, t)} />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    label: { ...typography.label, color: color.muted },
    weeks: { flexDirection: "row", justifyContent: "space-between", gap: space[10] },
    note: { ...typography.body, color: color.muted },
  });
}
