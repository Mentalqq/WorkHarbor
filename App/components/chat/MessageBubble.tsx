import { Pressable, StyleSheet, Text, View } from "react-native";
import { useTranslation } from "../../lib/language";
import { radius, space, typography, useStyles, type Theme } from "../../lib/theme";

type Props = { body: string; isMine: boolean; caption: string | null; failed?: boolean; onRetry?: () => void };

export function MessageBubble({ body, isMine, caption, failed = false, onRetry }: Props) {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);

  return (
    <View style={[styles.container, isMine ? styles.mine : styles.theirs]}>
      <View style={[styles.bubble, isMine && styles.bubbleMine, failed && styles.bubbleFailed]}>
        <Text style={styles.body}>{body}</Text>
      </View>
      {caption ? <Text style={[styles.caption, failed && styles.captionFailed]}>{caption}</Text> : null}
      {onRetry ? (
        <Pressable accessibilityRole="button" hitSlop={space[10]} onPress={onRetry}>
          <Text style={styles.retry}>{t("chat.retry")}</Text>
        </Pressable>
      ) : null}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    container: { maxWidth: "80%", gap: space[4] },
    mine: { alignSelf: "flex-end", alignItems: "flex-end" },
    theirs: { alignSelf: "flex-start", alignItems: "flex-start" },
    bubble: {
      paddingVertical: space[10],
      paddingHorizontal: space[14],
      borderRadius: radius.card,
      borderWidth: 1,
      borderColor: "transparent",
      backgroundColor: color.surface,
    },
    bubbleMine: { backgroundColor: color.tint },
    bubbleFailed: { borderColor: color.error },
    body: { ...typography.body, color: color.ink },
    caption: { ...typography.footnote, color: color.placeholder },
    captionFailed: { color: color.error },
    retry: { ...typography.bodyBold, color: color.accentText },
  });
}
