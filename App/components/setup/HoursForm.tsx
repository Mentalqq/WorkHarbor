import { useState } from "react";
import { StyleSheet, Text } from "react-native";
import { useAction } from "../../hooks/use-action";
import { useSetupFlow } from "../../hooks/use-setup-flow";
import { errorMessage } from "../../lib/errors";
import { applyToDays, fromWindows, hoursProblems, toWindows, workingWeek, type DayHours } from "../../lib/hours";
import { useTranslation } from "../../lib/language";
import { useSession } from "../../lib/session";
import { useSpecialist } from "../../lib/specialist";
import { specialistApi, type SpecialistProfile, type Weekday } from "../../lib/specialist-api";
import { typography, useStyles, type Theme } from "../../lib/theme";
import { ErrorBanner } from "../ErrorBanner";
import { Heading } from "../Heading";
import { PrimaryButton } from "../PrimaryButton";
import { StepScreen } from "../StepScreen";
import { DayHoursSheet } from "./DayHoursSheet";
import { DayRow } from "./DayRow";

export function HoursForm({ profile }: { profile: SpecialistProfile }) {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { user } = useSession();
  const { setProfile } = useSpecialist();
  const flow = useSetupFlow("hours");
  const [days, setDays] = useState(() => fromWindows(profile.availability));
  const [openDay, setOpenDay] = useState<Weekday | null>(null);
  const { busy, error, run } = useAction();
  const problems = hoursProblems(days);
  const otherZone = profile.timeZoneId !== Intl.DateTimeFormat().resolvedOptions().timeZone;

  function change(next: DayHours) {
    setDays((current) => current.map((day) => (day.day === next.day ? next : day)));
  }

  function submit() {
    if (Object.keys(problems).length > 0) return;
    void run(async () => {
      setProfile(await specialistApi.setAvailability(toWindows(days)));
      flow.done();
    });
  }

  return (
    <StepScreen
      step={flow.header}
      onBack={flow.back}
      footer={
        <PrimaryButton
          label={flow.submitLabel}
          onPress={submit}
          loading={busy}
          disabled={Object.keys(problems).length > 0}
        />
      }
    >
      <Heading title={t("setup.hours.title")}>{t("setup.hours.subtitle")}</Heading>
      {otherZone ? <Text style={styles.zone}>{t("setup.hours.timeZone", { zone: profile.timeZoneId })}</Text> : null}
      {days.map((day) => (
        <DayRow
          key={day.day}
          day={day}
          problem={problems[day.day]}
          onToggle={(enabled) => change({ ...day, enabled })}
          onEdit={() => setOpenDay(day.day)}
        />
      ))}
      <ErrorBanner message={errorMessage(error, t)} />
      <DayHoursSheet
        day={days.find((day) => day.day === openDay) ?? null}
        onChange={change}
        onApplyWeekdays={(source) =>
          setDays((current) => applyToDays(current, source, workingWeek(user?.location?.countryCode ?? null)))
        }
        onClose={() => setOpenDay(null)}
      />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    zone: { ...typography.footnote, color: theme.color.muted },
  });
}
