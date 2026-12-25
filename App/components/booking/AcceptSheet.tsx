import { useState } from "react";
import { StyleSheet, View } from "react-native";
import { latinDigits } from "../../lib/digits";
import { useTranslation } from "../../lib/language";
import { parsePrice, priceInput } from "../../lib/price";
import { space } from "../../lib/theme";
import { BottomSheet } from "../BottomSheet";
import { ErrorBanner } from "../ErrorBanner";
import { PrimaryButton } from "../PrimaryButton";
import { TextField } from "../TextField";

// Mirror the Bookings module's accept rules.
const MIN_MINUTES = 15;
const MAX_MINUTES = 1440;

type Props = {
  price: number;
  currencyCode: string;
  busy: boolean;
  error: string | null;
  onAccept: (durationMinutes: number, price: number) => void;
  onClose: () => void;
};

function wholeNumber(text: string): number | null {
  const digits = latinDigits(text.trim());
  return /^\d*$/.test(digits) ? Number(digits) : null;
}

export function AcceptSheet({ price, currencyCode, busy, error, onAccept, onClose }: Props) {
  const { t } = useTranslation();
  const [hours, setHours] = useState("1");
  const [minutes, setMinutes] = useState("0");
  const [priceText, setPriceText] = useState(priceInput(price));
  const hourCount = wholeNumber(hours);
  const minuteCount = wholeNumber(minutes);
  const duration = hourCount === null || minuteCount === null ? 0 : hourCount * 60 + minuteCount;
  const durationValid = duration >= MIN_MINUTES && duration <= MAX_MINUTES;
  const parsed = parsePrice(priceText);

  return (
    <BottomSheet title={t("accept.title")} onClose={onClose}>
      <View style={styles.row}>
        <View style={styles.field}>
          <TextField label={t("accept.hours")} value={hours} onChangeText={setHours} keyboardType="number-pad" />
        </View>
        <View style={styles.field}>
          <TextField label={t("accept.minutes")} value={minutes} onChangeText={setMinutes} keyboardType="number-pad" />
        </View>
      </View>
      <ErrorBanner message={durationValid ? null : t("accept.durationInvalid")} />
      <TextField
        label={t("accept.price", { currency: currencyCode })}
        value={priceText}
        onChangeText={setPriceText}
        keyboardType="decimal-pad"
        error={parsed === null ? t("setup.services.priceInvalid") : null}
      />
      <ErrorBanner message={error} />
      <PrimaryButton
        label={t("booking.action.accept")}
        onPress={() => {
          if (parsed !== null) onAccept(duration, parsed);
        }}
        disabled={!durationValid || parsed === null}
        loading={busy}
      />
    </BottomSheet>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: "row", gap: space[10] },
  field: { flex: 1, minWidth: 0 },
});
