import { Pressable, StyleSheet, View } from "react-native";
import { ContentText } from "../ContentText";
import type { Booking } from "../../lib/bookings-api";
import { catalogName } from "../../lib/catalog-names";
import { formatDateTime } from "../../lib/dates";
import { useTranslation } from "../../lib/language";
import { formatMoney } from "../../lib/money";
import { radius, space, typography, useStyles, type Theme } from "../../lib/theme";
import { Avatar } from "../Avatar";

export function BookingCard({ booking, onOpen }: { booking: Booking; onOpen: () => void }) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { otherParty, service } = booking;
  const name = otherParty.fullName ?? t("bookings.unnamed");

  return (
    <Pressable accessibilityRole="button" onPress={onOpen} style={styles.card}>
      <Avatar name={name} photoFileId={otherParty.photoFileId} externalPhotoUrl={otherParty.externalPhotoUrl} />
      <View style={styles.texts}>
        <ContentText style={styles.name}>{name}</ContentText>
        <ContentText style={styles.body}>{catalogName(language, service.key, service.name)}</ContentText>
        <ContentText style={styles.body}>{formatDateTime(booking.startsAt, booking.timeZoneId, language)}</ContentText>
        <ContentText style={styles.status}>{t(`booking.status.${booking.status}`)}</ContentText>
        <ContentText style={styles.price}>{formatMoney(booking.price, booking.currencyCode, language)}</ContentText>
      </View>
    </Pressable>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    card: {
      flexDirection: "row",
      gap: space[12],
      padding: space[16],
      borderRadius: radius.card,
      backgroundColor: color.surface,
    },
    texts: { flex: 1, minWidth: 0, gap: space[4] },
    name: { ...typography.cardTitle, color: color.ink },
    body: { ...typography.body, color: color.muted },
    status: { ...typography.label, color: color.accentText },
    price: { ...typography.bodyBold, color: color.ink },
  });
}
