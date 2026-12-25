import { Pressable, StyleSheet, View } from "react-native";
import { ContentText } from "../ContentText";
import { useTranslation } from "../../lib/language";
import { formatMoney } from "../../lib/money";
import type { SpecialistSummary } from "../../lib/search-api";
import { radius, space, typography, useStyles, type Theme } from "../../lib/theme";
import { Avatar } from "../Avatar";
import { SaveButton } from "./SaveButton";

type Props = {
  specialist: SpecialistSummary;
  trades: string;
  onOpen: () => void;
  onToggleSaved: (saved: boolean) => void;
};

export function SpecialistCard({ specialist, trades, onOpen, onToggleSaved }: Props) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const name = specialist.fullName ?? t("specialist.unnamed");

  return (
    <View style={styles.card}>
      <Pressable accessibilityRole="button" accessibilityLabel={name} onPress={onOpen} style={styles.body}>
        <Avatar name={name} photoFileId={specialist.photoFileId} externalPhotoUrl={specialist.externalPhotoUrl} />
        <View style={styles.texts}>
          <ContentText style={styles.name}>{name}</ContentText>
          {trades ? <ContentText style={styles.trades}>{trades}</ContentText> : null}
          {specialist.bioSnippet ? (
            <ContentText numberOfLines={3} style={styles.bio}>
              {specialist.bioSnippet}
            </ContentText>
          ) : null}
          {specialist.fromPrice !== null ? (
            <ContentText style={styles.price}>
              {t("specialist.from", { price: formatMoney(specialist.fromPrice, specialist.currencyCode, language) })}
            </ContentText>
          ) : null}
          <ContentText style={styles.reviews}>{t("specialist.noReviews")}</ContentText>
        </View>
      </Pressable>
      <SaveButton name={name} saved={specialist.isSaved} onToggle={onToggleSaved} />
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    card: {
      flexDirection: "row",
      alignItems: "flex-start",
      gap: space[10],
      padding: space[16],
      borderRadius: radius.card,
      backgroundColor: color.surface,
    },
    body: { flex: 1, minWidth: 0, flexDirection: "row", gap: space[12] },
    texts: { flex: 1, minWidth: 0, gap: space[4] },
    name: { ...typography.cardTitle, color: color.ink },
    trades: { ...typography.label, color: color.accentText },
    bio: { ...typography.body, color: color.muted },
    price: { ...typography.bodyBold, color: color.ink },
    reviews: { ...typography.footnote, color: color.placeholder },
  });
}
