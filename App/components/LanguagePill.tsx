import { useState } from "react";
import { Pressable, StyleSheet, Text } from "react-native";
import { useTranslation } from "../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon } from "./Icon";
import { LanguageSheet } from "./LanguageSheet";

export function LanguagePill() {
  const { theme, styles } = useStyles(createStyles);
  const { language, t } = useTranslation();
  const [open, setOpen] = useState(false);

  return (
    <>
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={t("language.title")}
        hitSlop={space[8]}
        onPress={() => setOpen(true)}
        style={styles.pill}
      >
        <Icon name="globe" size={16} color={theme.color.muted} strokeWidth={1.9} />
        <Text style={styles.code}>{language.toUpperCase()}</Text>
        <Icon name="chevronDown" size={12} color={theme.color.muted} strokeWidth={2.2} />
      </Pressable>
      <LanguageSheet visible={open} onClose={() => setOpen(false)} />
    </>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    pill: {
      height: size.pill,
      flexDirection: "row",
      alignItems: "center",
      gap: space[6],
      paddingStart: space[8],
      paddingEnd: space[10],
      borderRadius: radius.pill,
      backgroundColor: color.surface,
    },
    code: { ...typography.label, color: color.ink },
  });
}
