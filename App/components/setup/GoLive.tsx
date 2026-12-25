import { router } from "expo-router";
import { StyleSheet, Text } from "react-native";
import { useAction } from "../../hooks/use-action";
import { useSetupFlow } from "../../hooks/use-setup-flow";
import { ApiError } from "../../lib/http";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { routes } from "../../lib/session";
import { missingForGoLive, requirementHref, stepHref, type RequiredStep } from "../../lib/setup-steps";
import { useSpecialist } from "../../lib/specialist";
import { specialistApi, type SpecialistProfile } from "../../lib/specialist-api";
import { typography, useStyles, type Theme } from "../../lib/theme";
import { ErrorBanner } from "../ErrorBanner";
import { Heading } from "../Heading";
import type { IconName } from "../Icon";
import { NavRow } from "../NavRow";
import { PrimaryButton } from "../PrimaryButton";
import { StepScreen } from "../StepScreen";

const icons: Record<RequiredStep, IconName> = {
  name: "user",
  description: "edit",
  services: "briefcase",
  payMethods: "card",
};

export function GoLive({ profile }: { profile: SpecialistProfile }) {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { setProfile, refresh } = useSpecialist();
  const flow = useSetupFlow("publish");
  const { busy, error, run } = useAction();
  const live = profile.status === "live";
  const missing = missingForGoLive(profile.steps);

  function publish() {
    void run(async () => {
      try {
        setProfile(await specialistApi.publish());
      } catch (failure) {
        // 409: the server still misses something this screen does not show yet.
        if (failure instanceof ApiError && failure.status === 409) await refresh();
        throw failure;
      }
    });
  }

  return (
    <StepScreen
      step={flow.header}
      onBack={flow.back}
      footer={
        live ? (
          <PrimaryButton label={t("common.done")} onPress={() => router.dismissTo(routes.bookings)} />
        ) : (
          <PrimaryButton
            label={t("setup.publish.action")}
            onPress={publish}
            loading={busy}
            disabled={missing.length > 0}
          />
        )
      }
    >
      {live ? (
        <Heading title={t("setup.publish.live")}>
          {t(profile.isHidden ? "setup.publish.hidden" : "setup.publish.liveMessage")}
        </Heading>
      ) : (
        <>
          <Heading title={t("setup.publish.title")}>
            {t(missing.length > 0 ? "setup.publish.missing" : "setup.publish.ready")}
          </Heading>
          {missing.map((requirement) => (
            <NavRow
              key={requirement}
              icon={icons[requirement]}
              title={t(`setup.publish.${requirement}`)}
              onPress={() => router.push(requirementHref(requirement))}
            />
          ))}
          {profile.steps.availability ? null : (
            <>
              <Text style={styles.note}>{t("setup.publish.noHours")}</Text>
              <NavRow
                icon="clock"
                title={t("setup.publish.addHours")}
                onPress={() => router.push(stepHref("hours", true))}
              />
            </>
          )}
        </>
      )}
      <ErrorBanner message={errorMessage(error, t)} />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    note: { ...typography.footnote, color: theme.color.muted },
  });
}
