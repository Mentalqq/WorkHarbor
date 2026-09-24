import { useMemo } from "react";
import { Modal, Pressable, StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { languages, type Language } from "../lib/i18n";
import { useTranslation } from "../lib/language";
import { radius, size, space, typography, useTheme, type Theme } from "../lib/theme";
import { DirectionView } from "./DirectionView";
import { Icon } from "./Icon";

type Props = {
  visible: boolean;
  onClose: () => void;
};

export function LanguageSheet({ visible, onClose }: Props) {
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.bottom), [theme, insets.bottom]);
  const { language, setLanguage, t } = useTranslation();

  function choose(code: Language) {
    setLanguage(code);
    onClose();
  }

  return (
    <Modal visible={visible} transparent animationType="slide" statusBarTranslucent onRequestClose={onClose}>
      <DirectionView>
        <Pressable style={styles.backdrop} onPress={onClose} accessibilityLabel={t("language.title")}>
          <Pressable style={styles.sheet}>
            <View style={styles.grabber} />
            <View style={styles.header}>
              <Text accessibilityRole="header" style={styles.title}>
                {t("language.title")}
              </Text>
              <Text style={styles.footnote}>{t("language.footnote")}</Text>
            </View>
            <View style={styles.options}>
              {languages.map((option) => {
                const selected = option.code === language;
                return (
                  <Pressable
                    key={option.code}
                    accessibilityRole="button"
                    accessibilityState={{ selected }}
                    onPress={() => choose(option.code)}
                    style={[styles.option, selected && styles.optionSelected]}
                  >
                    <View style={styles.names}>
                      <Text style={styles.nativeName}>{option.nativeName}</Text>
                      <Text style={styles.englishName}>{option.englishName}</Text>
                    </View>
                    {selected ? (
                      <View style={styles.checkBadge}>
                        <Icon name="check" size={13} color={theme.color.onAccent} strokeWidth={3} />
                      </View>
                    ) : (
                      <View style={styles.ring} />
                    )}
                  </Pressable>
                );
              })}
            </View>
          </Pressable>
        </Pressable>
      </DirectionView>
    </Modal>
  );
}

function createStyles(theme: Theme, insetBottom: number) {
  const { color } = theme;
  return StyleSheet.create({
    backdrop: { flex: 1, backgroundColor: color.scrim, justifyContent: "flex-end" },
    sheet: {
      backgroundColor: color.bg,
      borderTopLeftRadius: radius.bottomSheet,
      borderTopRightRadius: radius.bottomSheet,
      paddingTop: space[10],
      paddingHorizontal: space[20],
      paddingBottom: insetBottom + space[28],
      gap: space[14],
    },
    grabber: {
      alignSelf: "center",
      width: size.grabberWidth,
      height: size.grabberHeight,
      borderRadius: radius.pill,
      backgroundColor: color.border,
    },
    header: { gap: space[4] },
    title: { ...typography.title, color: color.ink },
    footnote: { ...typography.footnote, color: color.muted },
    options: { gap: space[8] },
    option: {
      height: size.optionRow,
      flexDirection: "row",
      alignItems: "center",
      gap: space[12],
      paddingHorizontal: space[16],
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: "transparent",
      backgroundColor: color.surface,
    },
    optionSelected: { backgroundColor: color.tint, borderColor: color.accent },
    names: { flex: 1, minWidth: 0, flexDirection: "row", alignItems: "baseline", gap: space[10] },
    nativeName: { ...typography.cardTitle, color: color.ink },
    englishName: { ...typography.cardSubtitle, color: color.muted },
    checkBadge: {
      width: size.checkBadge,
      height: size.checkBadge,
      borderRadius: radius.pill,
      backgroundColor: color.accent,
      alignItems: "center",
      justifyContent: "center",
    },
    ring: {
      width: size.checkBadge,
      height: size.checkBadge,
      borderRadius: radius.pill,
      borderWidth: 1.5,
      borderColor: color.muted,
      opacity: 0.5,
    },
  });
}
