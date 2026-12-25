import { useState } from "react";
import { StyleSheet, Text, View } from "react-native";
import { useAction } from "../../hooks/use-action";
import { useResource } from "../../hooks/use-resource";
import { MAX_SERVICES, MAX_TRADES, useServicesForm } from "../../hooks/use-services-form";
import { useSetupFlow } from "../../hooks/use-setup-flow";
import { catalogName } from "../../lib/catalog-names";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { specialistApi, type SpecialistProfile, type Trade } from "../../lib/specialist-api";
import { space, typography, useStyles, type Theme } from "../../lib/theme";
import { ChoiceRow } from "../ChoiceRow";
import { ErrorBanner } from "../ErrorBanner";
import { ErrorState } from "../ErrorState";
import { Heading } from "../Heading";
import { LoadingView } from "../LoadingView";
import { PrimaryButton } from "../PrimaryButton";
import { StepScreen } from "../StepScreen";
import { ServiceRow } from "./ServiceRow";

export function ServicesForm({ profile }: { profile: SpecialistProfile }) {
  const flow = useSetupFlow("services");
  const { state, retry } = useResource(specialistApi.getTrades);

  if (state.status === "loading") return <LoadingView />;
  if (state.status === "error") return <ErrorState error={state.error} onRetry={retry} />;
  return <LoadedServicesForm profile={profile} catalog={state.data} flow={flow} />;
}

type LoadedProps = { profile: SpecialistProfile; catalog: Trade[]; flow: ReturnType<typeof useSetupFlow> };

function LoadedServicesForm({ profile, catalog, flow }: LoadedProps) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const form = useServicesForm(profile, catalog);
  const [attempted, setAttempted] = useState(false);
  const { busy, error, run } = useAction();

  const countProblem =
    form.chosenCount === 0
      ? t("setup.services.none")
      : form.chosenCount > MAX_SERVICES
        ? t("setup.services.tooMany", { max: MAX_SERVICES })
        : null;

  function submit() {
    setAttempted(true);
    if (!form.valid) return;
    void run(async () => {
      await form.save();
      flow.done();
    });
  }

  return (
    <StepScreen
      step={flow.header}
      onBack={flow.back}
      footer={<PrimaryButton label={flow.submitLabel} onPress={submit} loading={busy} />}
    >
      <Heading title={t("setup.services.title")}>{t("setup.services.subtitle", { max: MAX_TRADES })}</Heading>
      <View style={styles.group}>
        <Text style={styles.groupTitle}>{t("setup.services.trades")}</Text>
        {catalog.map((trade) => {
          const selected = form.tradeIds.includes(trade.id);
          return (
            <ChoiceRow
              key={trade.id}
              label={catalogName(language, trade.key, trade.name)}
              checked={selected}
              disabled={!selected && form.tradeIds.length >= MAX_TRADES}
              onPress={() => form.toggleTrade(trade.id)}
            />
          );
        })}
      </View>
      {catalog
        .filter((trade) => form.tradeIds.includes(trade.id))
        .map((trade) => (
          <View key={trade.id} style={styles.group}>
            <Text style={styles.groupTitle}>{catalogName(language, trade.key, trade.name)}</Text>
            {trade.services.map((service) => (
              <ServiceRow
                key={service.id}
                name={catalogName(language, service.key, service.name)}
                price={form.prices[service.id]}
                currencyCode={profile.currencyCode}
                showError={attempted}
                onToggle={() => form.toggleService(service.id)}
                onChangePrice={(text) => form.setPrice(service.id, text)}
              />
            ))}
          </View>
        ))}
      <ErrorBanner message={(attempted ? countProblem : null) ?? errorMessage(error, t)} />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    group: { gap: space[8] },
    groupTitle: { ...typography.label, color: theme.color.muted },
  });
}
