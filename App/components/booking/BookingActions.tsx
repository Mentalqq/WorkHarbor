import { Fragment, useState } from "react";
import { StyleSheet, Text } from "react-native";
import { useAction } from "../../hooks/use-action";
import { ApiError } from "../../lib/http";
import { actionsFor, type BookingAction } from "../../lib/booking-actions";
import { bookingsApi, type Booking } from "../../lib/bookings-api";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { typography, useStyles, type Theme } from "../../lib/theme";
import { ConfirmSheet } from "../ConfirmSheet";
import { ErrorBanner } from "../ErrorBanner";
import { PrimaryButton } from "../PrimaryButton";
import { SecondaryButton } from "../SecondaryButton";
import { AcceptSheet } from "./AcceptSheet";

type Confirmable = Extract<BookingAction, "withdraw" | "cancel" | "decline">;

function send(action: Exclude<BookingAction, "accept">, id: string): Promise<unknown> {
  if (action === "decline") return bookingsApi.decline(id);
  if (action === "start") return bookingsApi.start(id);
  if (action === "complete") return bookingsApi.complete(id);
  return bookingsApi.cancel(id);
}

export function BookingActions({ booking, refresh }: { booking: Booking; refresh: () => Promise<void> }) {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);
  const [sheet, setSheet] = useState<Confirmable | "accept" | null>(null);
  // The server answers 409 for a changed booking and for an overlap; only the first changes the status.
  const [refusedAt, setRefusedAt] = useState<Booking["status"] | null>(null);
  const { busy, error, run } = useAction();

  function perform(call: () => Promise<unknown>) {
    setRefusedAt(null);
    void run(async () => {
      try {
        await call();
      } catch (failure) {
        if (!(failure instanceof ApiError) || failure.status !== 409) throw failure;
        setRefusedAt(booking.status);
      }
      setSheet(null);
      await refresh();
    });
  }

  function press(action: BookingAction) {
    if (action === "start" || action === "complete") perform(() => send(action, booking.id));
    else setSheet(action);
  }

  const failure = errorMessage(error, t);

  return (
    <>
      {refusedAt ? (
        <Text style={styles.changed}>{t(refusedAt === booking.status ? "booking.refused" : "booking.changed")}</Text>
      ) : null}
      {sheet ? null : <ErrorBanner message={failure} />}
      {actionsFor(booking.myRole, booking.status).map((action) => {
        const Button =
          action === "accept" || action === "start" || action === "complete" ? PrimaryButton : SecondaryButton;
        const tooEarly = action === "start" && !booking.canStart;
        return (
          <Fragment key={action}>
            <Button label={t(`booking.action.${action}`)} onPress={() => press(action)} disabled={busy || tooEarly} />
            {tooEarly ? <Text style={styles.hint}>{t("booking.startHint")}</Text> : null}
          </Fragment>
        );
      })}
      {sheet === "accept" ? (
        <AcceptSheet
          price={booking.price}
          currencyCode={booking.currencyCode}
          busy={busy}
          error={failure}
          onAccept={(minutes, price) => perform(() => bookingsApi.accept(booking.id, minutes, price))}
          onClose={() => setSheet(null)}
        />
      ) : sheet ? (
        <ConfirmSheet
          title={t(`confirm.${sheet}.title`)}
          message={t(`confirm.${sheet}.message`)}
          keepLabel={t(`confirm.${sheet}.keep`)}
          confirmLabel={t(`booking.action.${sheet}`)}
          busy={busy}
          error={failure}
          onKeep={() => setSheet(null)}
          onConfirm={() => perform(() => send(sheet, booking.id))}
        />
      ) : null}
    </>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    changed: { ...typography.bodyBold, color: theme.color.error },
    hint: { ...typography.footnote, color: theme.color.muted },
  });
}
