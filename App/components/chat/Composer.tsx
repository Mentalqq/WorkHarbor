import { useState } from "react";
import { StyleSheet, TextInput, View } from "react-native";
import { useTranslation } from "../../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";
import { SecondaryButton } from "../SecondaryButton";

const MAX_MESSAGE_LENGTH = 2000;

export function Composer({ onSend }: { onSend: (body: string) => void }) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const [text, setText] = useState("");
  const body = text.trim();

  function send() {
    if (!body) return;
    setText("");
    onSend(body);
  }

  return (
    <View style={styles.row}>
      <TextInput
        accessibilityLabel={t("chat.placeholder")}
        placeholder={t("chat.placeholder")}
        placeholderTextColor={theme.color.placeholder}
        value={text}
        onChangeText={setText}
        maxLength={MAX_MESSAGE_LENGTH}
        multiline
        style={styles.input}
      />
      <SecondaryButton label={t("chat.send")} onPress={send} disabled={!body} />
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    row: { flexDirection: "row", alignItems: "flex-end", gap: space[8] },
    input: {
      ...typography.inputCompact,
      flex: 1,
      minWidth: 0,
      minHeight: size.control,
      maxHeight: size.textArea,
      paddingHorizontal: space[14],
      paddingVertical: space[12],
      borderRadius: radius.control,
      backgroundColor: color.surface,
      color: color.ink,
    },
  });
}
