import { StyleSheet, Text, TextInput, View } from "react-native";
import { useTranslation } from "../../lib/language";
import { parsePrice } from "../../lib/price";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";
import { ChoiceRow } from "../ChoiceRow";

type Props = {
  name: string;
  price: string | undefined;
  currencyCode: string;
  showError: boolean;
  onToggle: () => void;
  onChangePrice: (text: string) => void;
};

export function ServiceRow({ name, price, currencyCode, showError, onToggle, onChangePrice }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const invalid = showError && price !== undefined && parsePrice(price) === null;

  return (
    <View style={styles.container}>
      <ChoiceRow label={name} checked={price !== undefined} onPress={onToggle} />
      {price !== undefined ? (
        <View style={styles.priceRow}>
          <TextInput
            accessibilityLabel={t("setup.services.price", { service: name })}
            value={price}
            onChangeText={onChangePrice}
            keyboardType="decimal-pad"
            placeholder={t("setup.services.pricePlaceholder")}
            placeholderTextColor={theme.color.placeholder}
            style={[styles.input, invalid && styles.inputError]}
          />
          <Text style={styles.currency}>{currencyCode}</Text>
        </View>
      ) : null}
      {invalid ? <Text style={styles.error}>{t("setup.services.priceInvalid")}</Text> : null}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    container: { gap: space[6] },
    priceRow: { flexDirection: "row", alignItems: "center", gap: space[8] },
    input: {
      ...typography.input,
      width: size.priceInput,
      height: size.control,
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: "transparent",
      backgroundColor: color.surface,
      paddingHorizontal: space[16],
      color: color.ink,
    },
    inputError: { borderColor: color.error },
    currency: { ...typography.bodyBold, color: color.muted },
    error: { ...typography.footnote, color: color.error },
  });
}
