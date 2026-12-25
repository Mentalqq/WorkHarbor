import { ActivityIndicator, StyleSheet, Text, TextInput, View } from "react-native";
import { useTranslation } from "../../lib/language";
import { radius, space, typography, useStyles, type Theme } from "../../lib/theme";
import { Icon } from "../Icon";
import { floatingShadow } from "./floating-shadow";

type Props = {
  query: string;
  onChangeQuery: (text: string) => void;
  onSubmit: () => void;
  searching: boolean;
  tooShort: boolean;
};

export function AddressSearchBar({ query, onChangeQuery, onSubmit, searching, tooShort }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);

  return (
    <View style={styles.wrap}>
      <View style={styles.bar}>
        <Icon name="search" size={15} color={theme.color.placeholder} strokeWidth={2} />
        <TextInput
          value={query}
          onChangeText={onChangeQuery}
          onSubmitEditing={onSubmit}
          returnKeyType="search"
          placeholder={t("location.searchPlaceholder")}
          placeholderTextColor={theme.color.placeholder}
          accessibilityLabel={t("location.searchPlaceholder")}
          style={styles.input}
        />
        {searching ? <ActivityIndicator color={theme.color.accent} /> : null}
      </View>
      {tooShort ? <Text style={styles.hint}>{t("location.searchTooShort")}</Text> : null}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    wrap: { position: "absolute", top: space[12], start: space[16], end: space[16], gap: space[6] },
    bar: {
      height: 44,
      flexDirection: "row",
      alignItems: "center",
      gap: space[8],
      paddingHorizontal: space[14],
      borderRadius: radius.control,
      backgroundColor: color.floating,
      boxShadow: floatingShadow(color.shadow),
    },
    input: { ...typography.body, flex: 1, minWidth: 0, color: color.ink, padding: 0 },
    hint: {
      ...typography.footnote,
      alignSelf: "flex-start",
      paddingVertical: space[4],
      paddingHorizontal: space[10],
      borderRadius: radius.control,
      backgroundColor: color.floating,
      color: color.error,
    },
  });
}
