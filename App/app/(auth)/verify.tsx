import { Redirect, router, useLocalSearchParams } from "expo-router";
import { useState } from "react";
import { ActivityIndicator, Keyboard, StyleSheet, Text, View } from "react-native";
import { ErrorBanner } from "../../components/ErrorBanner";
import { Heading } from "../../components/Heading";
import { Icon } from "../../components/Icon";
import { OtpInput } from "../../components/OtpInput";
import { PrimaryButton } from "../../components/PrimaryButton";
import { RoleCards } from "../../components/RoleCards";
import { StepScreen } from "../../components/StepScreen";
import { accountApi } from "../../lib/account-api";
import { ApiError } from "../../lib/http";
import type { Role } from "../../lib/account-types";
import { brand } from "../../lib/brand";
import { authMode } from "../../lib/config";
import { resolveFormError } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { composePhone, nationalDigits } from "../../lib/phone";
import { routes, useSession } from "../../lib/session";
import { space, typography, useStyles, type Theme } from "../../lib/theme";

const OTP_LENGTH = 6;

// Keeps the number's "+" and digit groups in order inside right-to-left sentences.
function isolateLtr(text: string): string {
  return `\u2066${text}\u2069`;
}

type Params = { fullName?: string; dial?: string; national?: string };

export default function VerifyStep() {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const { fullName, dial, national } = useLocalSearchParams<Params>();
  const { user, signInWithPhone, updateUser } = useSession();
  const [code, setCode] = useState("");
  const [verifying, setVerifying] = useState(false);
  const [verified, setVerified] = useState(false);
  const [role, setRole] = useState<Role | null>(null);
  const [saving, setSaving] = useState(false);
  const [codeError, setCodeError] = useState<unknown>(null);
  const [saveError, setSaveError] = useState<unknown>(null);

  const phone = dial && national ? composePhone(dial, national) : null;
  if (!fullName || !dial || !national || !phone) return <Redirect href="/(auth)/phone" />;

  const wrongCode = codeError instanceof ApiError && codeError.status === 400;
  const banner = resolveFormError(wrongCode ? saveError : (codeError ?? saveError), [], t).banner;

  async function saveProfile(name: string) {
    updateUser(await accountApi.updateProfile(name));
  }

  async function verify(enteredCode: string) {
    if (!phone || !fullName) return;
    setVerifying(true);
    setCodeError(null);
    setSaveError(null);
    try {
      await signInWithPhone(phone, enteredCode);
    } catch (failure) {
      setCodeError(failure);
      setCode("");
      setVerifying(false);
      return;
    }
    setVerified(true);
    setVerifying(false);
    Keyboard.dismiss();
    try {
      await saveProfile(fullName);
    } catch (failure) {
      setSaveError(failure);
    }
  }

  function changeCode(next: string) {
    setCode(next);
    setCodeError(null);
    if (next.length === OTP_LENGTH) void verify(next);
  }

  async function submit() {
    if (!role || !fullName) return;
    setSaving(true);
    setSaveError(null);
    try {
      if (user?.fullName !== fullName) await saveProfile(fullName);
      updateUser(await accountApi.updateRole(role));
      router.push(routes.location);
    } catch (failure) {
      setSaveError(failure);
    } finally {
      setSaving(false);
    }
  }

  return (
    <StepScreen
      step={{ current: 2, total: 3 }}
      onBack={() => router.back()}
      footer={
        <PrimaryButton
          label={t("common.continue")}
          onPress={() => void submit()}
          disabled={!verified || !role}
          loading={saving}
        />
      }
    >
      <Heading title={t("verify.title")}>
        {t("verify.subtitle", { phone: isolateLtr(`${dial} ${nationalDigits(national)}`) })}{" "}
        <Text style={styles.link} accessibilityRole="link" onPress={() => router.back()}>
          {t("verify.changeNumber")}
        </Text>
      </Heading>

      <OtpInput
        value={code}
        onChange={changeCode}
        length={OTP_LENGTH}
        editable={!verified}
        hasError={wrongCode}
        accessibilityLabel={t("verify.title")}
      />

      <View style={styles.status}>
        {verifying ? <ActivityIndicator color={theme.color.accentText} /> : null}
        {verified ? (
          <>
            <Icon name="check" size={15} color={theme.color.accentText} strokeWidth={2.5} />
            <Text style={styles.verified}>{t("verify.verified")}</Text>
          </>
        ) : null}
        {wrongCode ? <Text style={styles.wrong}>{t("verify.wrongCode")}</Text> : null}
        {authMode === "mock" && !verified && !wrongCode ? (
          <Text style={styles.hint}>{t("verify.devHint")}</Text>
        ) : null}
      </View>
      <ErrorBanner message={banner} />

      <View style={styles.divider} />

      <Heading title={t("role.title", { brand: brand.name })}>{t("role.subtitle")}</Heading>
      <RoleCards value={role} onChange={setRole} />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    link: { ...typography.bodyBold, color: color.accentText },
    status: { flexDirection: "row", alignItems: "center", gap: space[6], minHeight: 21 },
    verified: { ...typography.bodyBold, color: color.accentText },
    wrong: { ...typography.bodyBold, color: color.error },
    hint: { ...typography.footnote, color: color.placeholder },
    divider: { height: 1, backgroundColor: color.border },
  });
}
