import { useState } from "react";
import { useAction } from "../../hooks/use-action";
import { useSetupFlow } from "../../hooks/use-setup-flow";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { useSpecialist } from "../../lib/specialist";
import { specialistApi, type PaymentMethod, type SpecialistProfile } from "../../lib/specialist-api";
import { ChoiceRow } from "../ChoiceRow";
import { ErrorBanner } from "../ErrorBanner";
import { Heading } from "../Heading";
import { PrimaryButton } from "../PrimaryButton";
import { StepScreen } from "../StepScreen";

// The API also has "inapp"; it is not offered until in-app payments exist.
const offered = ["cash", "directtransfer"] as const;

export function PaymentsForm({ profile }: { profile: SpecialistProfile }) {
  const { t } = useTranslation();
  const { setProfile } = useSpecialist();
  const flow = useSetupFlow("payments");
  const [methods, setMethods] = useState<PaymentMethod[]>(() =>
    offered.filter((method) => profile.paymentMethods.includes(method)),
  );
  const [attempted, setAttempted] = useState(false);
  const { busy, error, run } = useAction();

  function toggle(method: PaymentMethod) {
    setMethods((current) =>
      current.includes(method) ? current.filter((item) => item !== method) : [...current, method],
    );
  }

  function submit() {
    setAttempted(true);
    if (methods.length === 0) return;
    void run(async () => {
      setProfile(await specialistApi.setPaymentMethods(methods));
      flow.done();
    });
  }

  return (
    <StepScreen
      step={flow.header}
      onBack={flow.back}
      footer={<PrimaryButton label={flow.submitLabel} onPress={submit} loading={busy} />}
    >
      <Heading title={t("setup.payments.title")}>{t("setup.payments.subtitle")}</Heading>
      {offered.map((method) => (
        <ChoiceRow
          key={method}
          label={t(`setup.payments.${method}`)}
          checked={methods.includes(method)}
          onPress={() => toggle(method)}
        />
      ))}
      <ErrorBanner
        message={attempted && methods.length === 0 ? t("setup.payments.none") : errorMessage(error, t)}
      />
    </StepScreen>
  );
}
