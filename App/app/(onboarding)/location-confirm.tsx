import { Redirect, router, useLocalSearchParams } from "expo-router";
import { useState } from "react";
import { StyleSheet, Text, View } from "react-native";
import { CityCredit } from "../../components/CityCredit";
import { ErrorBanner } from "../../components/ErrorBanner";
import { Heading } from "../../components/Heading";
import { LockedField } from "../../components/LockedField";
import { PrimaryButton } from "../../components/PrimaryButton";
import { StepScreen } from "../../components/StepScreen";
import { TextField } from "../../components/TextField";
import { ToggleRow } from "../../components/ToggleRow";
import { accountApi } from "../../lib/account-api";
import { locationsApi } from "../../lib/locations-api";
import { resolveFormError } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { decodeDraft } from "../../lib/location-draft";
import { translateLocationName } from "../../lib/locationTranslations";
import { destinationFor, registrationStep, routes, useSession } from "../../lib/session";
import { space, typography, useStyles, type Theme } from "../../lib/theme";

const MAX_ADDRESS_LENGTH = 200;
const FIELD_NAMES = ["countryCode", "city", "region", "address", "latitude", "longitude", "postalCode"] as const;

export default function LocationConfirmStep() {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { user, updateUser } = useSession();
  const params = useLocalSearchParams<{ draft?: string }>();
  const draft = decodeDraft(params.draft);
  const [address, setAddress] = useState(draft?.address ?? "");
  const [isAddressPrivate, setIsAddressPrivate] = useState(true);
  const [attempted, setAttempted] = useState(false);
  const [saving, setSaving] = useState(false);
  const [serverError, setServerError] = useState<unknown>(null);

  if (!user) return null;
  if (!draft) return <Redirect href={routes.location} />;

  const trimmedAddress = address.trim();
  const server = resolveFormError(serverError, FIELD_NAMES, t);
  const addressError = (attempted && !trimmedAddress ? t("location.addressRequired") : null) ?? server.fields.address ?? null;
  const unplacedError =
    server.fields.region ?? server.fields.latitude ?? server.fields.longitude ?? server.fields.postalCode ?? null;
  const cityLabel = draft.cityId ? translateLocationName(draft.cityId, draft.cityName) : draft.cityName;

  async function submit() {
    if (!draft) return;
    setAttempted(true);
    setServerError(null);
    if (!trimmedAddress) return;

    setSaving(true);
    try {
      if (!draft.isCityMatched) {
        await locationsApi
          .suggestCity({
            countryCode: draft.countryCode,
            name: draft.cityName,
            latitude: draft.latitude,
            longitude: draft.longitude,
          })
          .catch(() => undefined);
      }
      const updated = await accountApi.updateLocation({
        countryCode: draft.countryCode,
        city: draft.cityName,
        region: draft.regionName,
        address: trimmedAddress,
        latitude: draft.latitude,
        longitude: draft.longitude,
        postalCode: draft.postalCode,
        isAddressPrivate,
      });
      updateUser(updated);
      router.replace(destinationFor(updated));
    } catch (failure) {
      setServerError(failure);
      setSaving(false);
    }
  }

  return (
    <StepScreen
      step={registrationStep(user.provider, "location")}
      onBack={() => (router.canGoBack() ? router.back() : router.replace(routes.location))}
      footer={<PrimaryButton label={t("common.continue")} onPress={() => void submit()} loading={saving} />}
    >
      <Heading title={t("location.confirmTitle")}>{t("location.confirmSubtitle")}</Heading>

      <View style={styles.fields}>
        <LockedField
          label={t("location.country")}
          value={translateLocationName(draft.countryId, draft.countryName)}
          error={server.fields.countryCode ?? null}
        />
        <View style={styles.fieldGroup}>
          <LockedField label={t("location.city")} value={cityLabel} error={server.fields.city ?? null} />
          <CityCredit style={styles.help} />
        </View>
        <View style={styles.fieldGroup}>
          <TextField
            label={t("location.address")}
            value={address}
            onChangeText={setAddress}
            maxLength={MAX_ADDRESS_LENGTH}
            error={addressError}
          />
          {addressError ? null : <Text style={styles.help}>{t("location.addressHelp")}</Text>}
        </View>
      </View>

      <ToggleRow
        icon="lock"
        title={t("location.privateTitle")}
        subtitle={t("location.privateSubtitle")}
        value={isAddressPrivate}
        onValueChange={setIsAddressPrivate}
      />
      <ErrorBanner message={server.banner ?? unplacedError} />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    fields: { gap: space[14] },
    fieldGroup: { gap: space[6] },
    help: { ...typography.legal, color: theme.color.placeholder, paddingHorizontal: 2 },
  });
}
