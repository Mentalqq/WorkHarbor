import { router } from "expo-router";
import { useCreateProfile } from "../../hooks/use-create-profile";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { homeFor, useSession } from "../../lib/session";
import { ErrorBanner } from "../ErrorBanner";
import { ErrorState } from "../ErrorState";
import { Heading } from "../Heading";
import { LoadingView } from "../LoadingView";
import { StepScreen } from "../StepScreen";
import { CityPicker } from "./CityPicker";

export function CreateProfile() {
  const { t } = useTranslation();
  const { user } = useSession();
  const { needsCity, busy, error, retry, chooseCity } = useCreateProfile();
  const countryCode = user?.location?.countryCode ?? null;

  if (!needsCity) return error ? <ErrorState error={error} onRetry={retry} /> : <LoadingView />;

  return (
    <StepScreen
      step={null}
      onBack={() => (router.canGoBack() ? router.back() : router.replace(homeFor(user)))}
      footer={null}
    >
      <Heading title={t("setup.city.title")}>{t("setup.city.subtitle")}</Heading>
      {countryCode ? (
        <CityPicker countryCode={countryCode} busy={busy} onChoose={(city) => chooseCity(city.id)} />
      ) : (
        <ErrorBanner message={t("setup.city.noCountry")} />
      )}
      <ErrorBanner message={errorMessage(error, t)} />
    </StepScreen>
  );
}
