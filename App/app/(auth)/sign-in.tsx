import { router } from "expo-router";
import { useMemo, useState } from "react";
import { ScrollView, StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { BrandMark } from "../../components/BrandMark";
import { BrandName } from "../../components/BrandName";
import { ErrorBanner } from "../../components/ErrorBanner";
import { Icon } from "../../components/Icon";
import { LanguagePill } from "../../components/LanguagePill";
import { ProviderButton, type ProviderButtonState } from "../../components/ProviderButton";
import { AppleMark, GoogleMark } from "../../components/ProviderMarks";
import type { ExternalProviderName } from "../../lib/account-types";
import { resolveFormError } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { destinationFor, useSession } from "../../lib/session";
import { size, space, typography, useTheme, type Theme } from "../../lib/theme";

const LANDING_MARK_SIZE = 48;
const CONFIRMATION_MS = 600;

type Flow = { provider: ExternalProviderName; phase: "busy" | "done" };

function wait(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

export default function SignIn() {
  const { t } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.top, insets.bottom), [theme, insets.top, insets.bottom]);
  const { signInWithProvider } = useSession();
  const [flow, setFlow] = useState<Flow | null>(null);
  const [error, setError] = useState<unknown>(null);

  async function signIn(provider: ExternalProviderName) {
    setError(null);
    setFlow({ provider, phase: "busy" });
    try {
      const user = await signInWithProvider(provider);
      setFlow({ provider, phase: "done" });
      await wait(CONFIRMATION_MS);
      router.replace(destinationFor(user));
    } catch (failure) {
      setError(failure);
      setFlow(null);
    }
  }

  function stateOf(provider: ExternalProviderName): ProviderButtonState {
    return flow?.provider === provider ? flow.phase : "idle";
  }

  return (
    <View style={styles.root}>
      <ScrollView contentContainerStyle={styles.content}>
        <View style={styles.hero}>
          <BrandMark size={LANDING_MARK_SIZE} />
          <Text style={styles.headline}>
            {t("landing.welcome")} <BrandName />
          </Text>
          <Text style={styles.tagline}>{t("landing.tagline")}</Text>
        </View>
  
        <View style={styles.topSpacer} />
  
        <View style={styles.buttons}>
          <ErrorBanner message={resolveFormError(error, [], t).banner} />
          <ProviderButton
            label={t("landing.google")}
            leading={<GoogleMark size={20} />}
            state={stateOf("google")}
            disabled={flow !== null}
            onPress={() => void signIn("google")}
          />
          <ProviderButton
            label={t("landing.apple")}
            leading={<AppleMark size={18} color={theme.color.ink} />}
            state={stateOf("apple")}
            disabled={flow !== null}
            onPress={() => void signIn("apple")}
          />
          <ProviderButton
            label={t("landing.phone")}
            leading={<Icon name="phone" size={20} color={theme.color.ink} />}
            state="idle"
            disabled={flow !== null}
            onPress={() => router.push("/(auth)/phone")}
          />
          <Text style={styles.legal}>{t("landing.legal")}</Text>
        </View>
  
        <View style={styles.bottomSpacer} />
      </ScrollView>
      <View style={styles.pillSlot}>
        <LanguagePill />
      </View>
    </View>
  );
}

function createStyles(theme: Theme, insetTop: number, insetBottom: number) {
  const { color } = theme;
  return StyleSheet.create({
    root: { flex: 1 },
    pillSlot: { position: "absolute", top: insetTop + space[12], end: space[20] },
    content: {
      flexGrow: 1,
      gap: space[40],
      paddingHorizontal: space[28],
      paddingTop: insetTop + space[40] + size.pill,
      paddingBottom: insetBottom + space[40],
    },
    hero: { alignItems: "center", gap: space[18] },
    headline: { ...typography.display, color: color.ink, textAlign: "center" },
    tagline: { ...typography.lead, color: color.muted, textAlign: "center", maxWidth: 320 },
    topSpacer: { flex: 1 },
    bottomSpacer: { flex: 0.5 },
    buttons: { gap: space[12] },
    legal: { ...typography.legal, color: color.muted, textAlign: "center", marginTop: space[4] },
  });
}
