import { router } from "expo-router";
import { useState } from "react";
import { StyleSheet, Text } from "react-native";
import { ErrorBanner } from "../../components/ErrorBanner";
import { Heading } from "../../components/Heading";
import { PhoneField } from "../../components/PhoneField";
import { PrimaryButton } from "../../components/PrimaryButton";
import { StepScreen } from "../../components/StepScreen";
import { TextField } from "../../components/TextField";
import { accountApi } from "../../lib/account-api";
import { resolveFormError } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { composePhone } from "../../lib/phone";
import { useSession } from "../../lib/session";
import { countries, DEFAULT_COUNTRY_CODE, findCountry, type Country } from "../../lib/places";
import { typography, useStyles, type Theme } from "../../lib/theme";

const MAX_NAME_LENGTH = 100;
const defaultCountry = findCountry(DEFAULT_COUNTRY_CODE) ?? countries[0];

export default function PhoneStep() {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { signOut } = useSession();
  const [fullName, setFullName] = useState("");
  const [country, setCountry] = useState<Country>(defaultCountry);
  const [number, setNumber] = useState("");
  const [attempted, setAttempted] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [serverError, setServerError] = useState<unknown>(null);

  const trimmedName = fullName.trim();
  const phone = composePhone(country.dial, number);
  const server = resolveFormError(serverError, ["fullName", "phone"], t);
  const nameError = (attempted && !trimmedName ? t("phone.nameRequired") : null) ?? server.fields.fullName ?? null;
  const phoneError = (attempted && !phone ? t("phone.numberInvalid") : null) ?? server.fields.phone ?? null;

  async function submit() {
    setAttempted(true);
    setServerError(null);
    if (!trimmedName || !phone) return;

    setSubmitting(true);
    try {
      await accountApi.requestOtp(phone);
      router.push({
        pathname: "/(auth)/verify",
        params: { fullName: trimmedName, dial: country.dial, national: number },
      });
    } catch (failure) {
      setServerError(failure);
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <StepScreen
      step={{ current: 1, total: 3 }}
      onBack={() => (router.canGoBack() ? router.back() : void signOut())}
      footer={
        <>
          <Text style={styles.footnote}>{t("phone.footnote")}</Text>
          <PrimaryButton label={t("common.continue")} onPress={() => void submit()} loading={submitting} />
        </>
      }
    >
      <Heading title={t("phone.title")}>{t("phone.subtitle")}</Heading>
      <TextField
        label={t("phone.nameLabel")}
        value={fullName}
        onChangeText={setFullName}
        placeholder={t("phone.namePlaceholder")}
        autoCapitalize="words"
        autoComplete="name"
        maxLength={MAX_NAME_LENGTH}
        error={nameError}
        tall
      />
      <PhoneField
        country={country}
        onCountryChange={setCountry}
        number={number}
        onNumberChange={setNumber}
        error={phoneError}
      />
      <ErrorBanner message={server.banner} />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    footnote: { ...typography.footnote, color: theme.color.placeholder, textAlign: "center" },
  });
}
