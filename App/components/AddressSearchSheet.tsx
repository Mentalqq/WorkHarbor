import { FlatList, Modal, Pressable, StyleSheet, Text } from "react-native";
import type { AddressSearchResult } from "../lib/location-types";
import { useTranslation } from "../lib/language";
import { radius, space, typography, useStyles, type Theme } from "../lib/theme";
import { DirectionView } from "./DirectionView";

type Props = {
  visible: boolean;
  results: readonly AddressSearchResult[];
  failed: boolean;
  onSelect: (result: AddressSearchResult) => void;
  onClose: () => void;
};

export function AddressSearchSheet({ visible, results, failed, onSelect, onClose }: Props) {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);

  return (
    <Modal visible={visible} transparent animationType="fade" statusBarTranslucent onRequestClose={onClose}>
      <DirectionView>
        <Pressable style={styles.backdrop} onPress={onClose} accessibilityLabel={t("location.searchTitle")}>
          <Pressable style={styles.sheet}>
            <Text style={styles.title}>{t("location.searchTitle")}</Text>
            {failed || results.length === 0 ? (
              <Text style={styles.message}>{failed ? t("common.searchError") : t("common.noResults")}</Text>
            ) : (
              <FlatList
                data={results}
                keyExtractor={(result) => `${result.latitude},${result.longitude},${result.label}`}
                renderItem={({ item }) => (
                  <Pressable accessibilityRole="button" onPress={() => onSelect(item)} style={styles.option}>
                    <Text style={styles.optionLabel}>{item.label}</Text>
                  </Pressable>
                )}
              />
            )}
            <Text style={styles.credit}>{t("location.searchCredit")}</Text>
          </Pressable>
        </Pressable>
      </DirectionView>
    </Modal>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    backdrop: {
      flex: 1,
      backgroundColor: color.scrim,
      alignItems: "center",
      justifyContent: "center",
      padding: space[24],
    },
    sheet: {
      width: "100%",
      maxWidth: 420,
      maxHeight: "70%",
      backgroundColor: color.bg,
      borderRadius: radius.sheet,
      borderWidth: 1,
      borderColor: color.border,
      paddingVertical: space[12],
    },
    title: { ...typography.label, color: color.muted, paddingHorizontal: space[20], paddingBottom: space[8] },
    message: { ...typography.input, color: color.muted, paddingHorizontal: space[20], paddingVertical: space[12] },
    option: { paddingVertical: space[12], paddingHorizontal: space[20] },
    optionLabel: { ...typography.input, color: color.ink },
    credit: { ...typography.footnote, color: color.placeholder, paddingHorizontal: space[20], paddingTop: space[8] },
  });
}
