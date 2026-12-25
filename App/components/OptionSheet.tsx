import { useState } from "react";
import { FlatList, Modal, Pressable, StyleSheet, Text, TextInput, View } from "react-native";
import { useTranslation } from "../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { DirectionView } from "./DirectionView";

export type SheetOption = { value: string; label: string; prefix?: string };

type Props = {
  visible: boolean;
  title: string;
  options: readonly SheetOption[];
  selected: string | null;
  onSelect: (value: string) => void;
  onClose: () => void;
  // Given when the server does the searching: the options are then shown as they come.
  onQueryChange?: (query: string) => void;
  emptyMessage?: string;
};

export function OptionSheet({
  visible,
  title,
  options,
  selected,
  onSelect,
  onClose,
  onQueryChange,
  emptyMessage,
}: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const [query, setQuery] = useState("");

  const [wasVisible, setWasVisible] = useState(visible);
  if (visible !== wasVisible) {
    setWasVisible(visible);
    setQuery("");
  }

  const filtered = onQueryChange
    ? options
    : options.filter((option) => option.label.toLowerCase().includes(query.toLowerCase()));

  function changeQuery(next: string) {
    setQuery(next);
    onQueryChange?.(next);
  }

  return (
    <Modal visible={visible} transparent animationType="fade" statusBarTranslucent onRequestClose={onClose}>
      <DirectionView>
        <Pressable style={styles.backdrop} onPress={onClose} accessibilityLabel={title}>
          <Pressable style={styles.sheet}>
            <Text style={styles.title}>{title}</Text>
            <TextInput
              value={query}
              onChangeText={changeQuery}
              placeholder={t("common.search")}
              placeholderTextColor={theme.color.placeholder}
              accessibilityLabel={t("common.search")}
              style={styles.search}
            />
            {filtered.length === 0 ? (
              <Text style={styles.noResults}>{emptyMessage ?? t("common.noResults")}</Text>
            ) : (
              <FlatList
                data={filtered}
                keyExtractor={(option) => option.value}
                renderItem={({ item }) => (
                  <Pressable
                    accessibilityRole="button"
                    accessibilityState={{ selected: item.value === selected }}
                    onPress={() => onSelect(item.value)}
                    style={styles.option}
                  >
                    {item.prefix ? <Text style={styles.prefix}>{item.prefix}</Text> : null}
                    <View style={styles.optionLabelWrap}>
                      <Text style={[styles.optionLabel, item.value === selected && styles.optionSelected]}>
                        {item.label}
                      </Text>
                    </View>
                  </Pressable>
                )}
              />
            )}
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
    search: {
      ...typography.inputCompact,
      height: size.control,
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: "transparent",
      backgroundColor: color.surface,
      paddingHorizontal: space[16],
      color: color.ink,
      marginHorizontal: space[20],
      marginBottom: space[8],
    },
    noResults: { ...typography.input, color: color.muted, paddingHorizontal: space[20], paddingVertical: space[12] },
    option: {
      flexDirection: "row",
      alignItems: "center",
      gap: space[10],
      paddingVertical: space[12],
      paddingHorizontal: space[20],
    },
    prefix: { fontSize: 20 },
    optionLabelWrap: { flex: 1, minWidth: 0 },
    optionLabel: { ...typography.input, color: color.ink },
    optionSelected: { color: color.accentText },
  });
}
