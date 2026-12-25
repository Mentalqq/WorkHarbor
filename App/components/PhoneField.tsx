import { useState } from "react";
import { Pressable, StyleSheet, Text, TextInput, View } from "react-native";
import { useTranslation } from "../lib/language";
import { countries, flagEmoji, findCountry, type Country } from "../lib/places";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon } from "./Icon";
import { OptionSheet, type SheetOption } from "./OptionSheet";

type Props = {
  country: Country;
  onCountryChange: (country: Country) => void;
  number: string;
  onNumberChange: (number: string) => void;
  error?: string | null;
};

const countryOptions: readonly SheetOption[] = countries.map((country) => ({
  value: country.code,
  label: `${country.name} (${country.dial})`,
  prefix: flagEmoji(country.code),
}));

export function PhoneField({ country, onCountryChange, number, onNumberChange, error }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const [open, setOpen] = useState(false);

  function choose(code: string) {
    setOpen(false);
    const next = findCountry(code);
    if (next) onCountryChange(next);
  }

  return (
    <View style={styles.field}>
      <Text style={styles.label}>{t("phone.numberLabel")}</Text>
      <View style={[styles.row, Boolean(error) && styles.rowError]}>
        <Pressable
          accessibilityRole="button"
          accessibilityLabel={t("phone.countryTitle")}
          onPress={() => setOpen(true)}
          style={styles.country}
        >
          <Text style={styles.flag}>{flagEmoji(country.code)}</Text>
          <Text style={styles.dial}>{country.dial}</Text>
          <Icon name="chevronDown" size={13} color={theme.color.tintIcon} strokeWidth={2} />
        </Pressable>
        <TextInput
          value={number}
          onChangeText={onNumberChange}
          accessibilityLabel={t("phone.numberLabel")}
          placeholder={t("phone.numberPlaceholder")}
          placeholderTextColor={theme.color.placeholder}
          keyboardType="phone-pad"
          autoComplete="tel-national"
          style={styles.number}
        />
      </View>
      {error ? <Text style={styles.error}>{error}</Text> : null}
      <OptionSheet
        visible={open}
        title={t("phone.countryTitle")}
        options={countryOptions}
        selected={country.code}
        onSelect={choose}
        onClose={() => setOpen(false)}
      />
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    field: { gap: space[6] },
    label: { ...typography.label, color: color.muted },
    row: {
      height: size.controlTall,
      flexDirection: "row",
      alignItems: "stretch",
      // Phone numbers read left-to-right in every language, so this row does not mirror in RTL.
      direction: "ltr",
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: "transparent",
      backgroundColor: color.tint,
    },
    rowError: { borderColor: color.error },
    country: {
      flexDirection: "row",
      alignItems: "center",
      gap: space[6],
      paddingHorizontal: space[14],
      borderEndWidth: 1,
      borderEndColor: color.tintBorder,
    },
    flag: { fontSize: 17 },
    dial: { ...typography.dial, color: color.tintText },
    number: { ...typography.input, flex: 1, minWidth: 0, paddingHorizontal: space[14], color: color.tintText },
    error: { ...typography.footnote, color: color.error },
  });
}
