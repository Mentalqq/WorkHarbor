import { useMemo } from "react";
import { StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import type { LocateNotice } from "../../hooks/use-locate";
import type { ReverseLookup } from "../../hooks/use-reverse-geocode";
import { useTranslation } from "../../lib/language";
import { addressLine, type LocationDraft } from "../../lib/location-draft";
import { radius, space, typography, useTheme, type Theme } from "../../lib/theme";
import { Icon } from "../Icon";
import { PrimaryButton } from "../PrimaryButton";

type Props = {
  lookup: ReverseLookup;
  draft: LocationDraft | null;
  locateNotice: LocateNotice;
  onContinue: () => void;
};

export function AddressCard({ lookup, draft, locateNotice, onContinue }: Props) {
  const { t } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.bottom), [theme, insets.bottom]);

  function cardMessage(): { text: string; tone: "hint" | "line" | "problem" } {
    if (!lookup) return { text: t("location.hint"), tone: "hint" };
    if (lookup.kind === "loading") return { text: t("location.finding"), tone: "hint" };
    if (lookup.kind === "failed") return { text: t("location.lookupError"), tone: "problem" };
    if (lookup.kind === "notFound") return { text: t("location.noAddress"), tone: "problem" };
    if (!lookup.data.isSupportedCountry) return { text: t("location.unsupported"), tone: "problem" };
    if (!draft) return { text: t("location.noAddress"), tone: "problem" };
    return { text: addressLine(draft), tone: "line" };
  }

  const message = cardMessage();
  const messageStyle = message.tone === "line" ? styles.lineText : message.tone === "problem" ? styles.problemText : styles.hintText;

  return (
    <View style={styles.card}>
      <View style={styles.cardLine}>
        <Icon name="clock" size={17} color={theme.color.tintIcon} strokeWidth={2} />
        <Text numberOfLines={1} style={[styles.cardText, messageStyle]}>
          {message.text}
        </Text>
      </View>
      {locateNotice ? (
        <Text style={styles.notice}>{t(locateNotice === "denied" ? "location.denied" : "location.unavailable")}</Text>
      ) : null}
      <PrimaryButton label={t("common.continue")} disabled={!draft} onPress={onContinue} />
    </View>
  );
}

function createStyles(theme: Theme, insetBottom: number) {
  const { color } = theme;
  return StyleSheet.create({
    card: {
      backgroundColor: color.floating,
      borderTopStartRadius: radius.bottomSheet,
      borderTopEndRadius: radius.bottomSheet,
      paddingTop: space[18],
      paddingHorizontal: space[20],
      paddingBottom: space[24] + insetBottom,
      gap: space[14],
      boxShadow: [{ offsetX: 0, offsetY: -8, blurRadius: 24, color: color.shadow }],
    },
    cardLine: { flexDirection: "row", alignItems: "center", gap: space[10] },
    cardText: { flex: 1, minWidth: 0 },
    hintText: { ...typography.input, color: color.placeholder },
    lineText: { ...typography.input, color: color.ink },
    problemText: { ...typography.input, color: color.error },
    notice: { ...typography.footnote, color: color.muted },
  });
}
