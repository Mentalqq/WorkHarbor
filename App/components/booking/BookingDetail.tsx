import { router } from "expo-router";
import { StyleSheet, Text, View } from "react-native";
import { usePolling } from "../../hooks/use-polling";
import { usePullToRefresh } from "../../hooks/use-pull-to-refresh";
import type { Booking } from "../../lib/bookings-api";
import { catalogName } from "../../lib/catalog-names";
import { differsFromDevice, formatClock, formatDateTime } from "../../lib/dates";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { leaveScreen } from "../../lib/leave-screen";
import { formatMoney } from "../../lib/money";
import { useSession } from "../../lib/session";
import { space, typography, useStyles, type Theme } from "../../lib/theme";
import { Avatar } from "../Avatar";
import { DetailRow } from "../DetailRow";
import { ErrorBanner } from "../ErrorBanner";
import { SecondaryButton } from "../SecondaryButton";
import { StepScreen } from "../StepScreen";
import { BookingActions } from "./BookingActions";

// How often an open job is checked for having become startable.
const START_CHECK_MS = 60_000;

type Props = { booking: Booking; refresh: () => Promise<void>; refreshError: unknown };

export function BookingDetail({ booking, refresh, refreshError }: Props) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { user } = useSession();
  const refreshControl = usePullToRefresh(refresh);
  const { otherParty, service, timeZoneId } = booking;
  const waitingToStart = booking.myRole === "specialist" && booking.status === "confirmed" && !booking.canStart;
  usePolling(refresh, waitingToStart ? START_CHECK_MS : null, false);
  const name = otherParty.fullName ?? t("bookings.unnamed");

  const end = ` - \u2066${formatClock(booking.endsAt, timeZoneId)}\u2069`;
  const zone = differsFromDevice(timeZoneId, booking.startsAt) ? ` (${t("booking.zone", { zone: timeZoneId })})` : "";
  const hiddenAddress =
    booking.myRole === "specialist" && booking.status === "held" ? t("booking.addressLater") : null;
  const address = booking.address ?? hiddenAddress;

  return (
    <StepScreen step={null} onBack={() => leaveScreen(user)} refreshControl={refreshControl} footer={null}>
      <Text accessibilityRole="header" style={styles.title}>
        {t("booking.title")}
      </Text>
      <Text style={styles.status}>{t(`booking.status.${booking.status}`)}</Text>
      <View style={styles.party}>
        <Avatar name={name} photoFileId={otherParty.photoFileId} externalPhotoUrl={otherParty.externalPhotoUrl} />
        <Text style={styles.name}>{name}</Text>
      </View>
      <DetailRow label={t("booking.service")} value={catalogName(language, service.key, service.name)} />
      <DetailRow label={t("booking.price")} value={formatMoney(booking.price, booking.currencyCode, language)} />
      <DetailRow
        label={t("booking.time")}
        value={`${formatDateTime(booking.startsAt, timeZoneId, language)}${end}${zone}`}
      />
      <DetailRow label={t("booking.city")} value={booking.city} />
      {address ? <DetailRow label={t("booking.address")} value={address} /> : null}
      {booking.note ? <DetailRow label={t("booking.note")} value={booking.note} /> : null}
      {booking.status === "held" && booking.expiresAt ? (
        <Text style={styles.expires}>
          {t("booking.expiresAt", { time: formatDateTime(booking.expiresAt, timeZoneId, language) })}
        </Text>
      ) : null}
      <ErrorBanner message={errorMessage(refreshError, t)} />
      <SecondaryButton label={t("booking.message")} onPress={() => router.push(`/chat/${booking.id}`)} />
      <BookingActions booking={booking} refresh={refresh} />
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    title: { ...typography.title, color: color.ink },
    status: { ...typography.bodyBold, color: color.accentText },
    party: { flexDirection: "row", alignItems: "center", gap: space[12] },
    name: { ...typography.cardTitle, color: color.ink, flexShrink: 1, minWidth: 0 },
    expires: { ...typography.body, color: color.muted },
  });
}
