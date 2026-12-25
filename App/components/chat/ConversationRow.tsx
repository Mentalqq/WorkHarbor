import { Pressable, StyleSheet, Text, View } from "react-native";
import { ContentText } from "../ContentText";
import type { Conversation } from "../../lib/conversations-api";
import { formatSentAt } from "../../lib/dates";
import { useTranslation } from "../../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";
import { Avatar } from "../Avatar";

export function ConversationRow({ conversation, onOpen }: { conversation: Conversation; onOpen: () => void }) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { otherParty, lastMessage, unreadCount } = conversation;
  const name = otherParty.fullName ?? t("bookings.unnamed");

  return (
    <Pressable accessibilityRole="button" onPress={onOpen} style={styles.row}>
      <Avatar name={name} photoFileId={otherParty.photoFileId} externalPhotoUrl={otherParty.externalPhotoUrl} />
      <View style={styles.texts}>
        <ContentText style={styles.name}>{name}</ContentText>
        <ContentText numberOfLines={1} style={[styles.preview, unreadCount > 0 && styles.previewUnread]}>
          {lastMessage.isMine ? t("messages.you", { message: lastMessage.body }) : lastMessage.body}
        </ContentText>
      </View>
      <View style={styles.meta}>
        <Text style={styles.time}>{formatSentAt(lastMessage.sentAt, language)}</Text>
        {unreadCount > 0 ? <View accessibilityLabel={t("messages.unread")} style={styles.dot} /> : null}
      </View>
    </Pressable>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    row: {
      flexDirection: "row",
      alignItems: "center",
      gap: space[12],
      padding: space[14],
      borderRadius: radius.card,
      backgroundColor: color.surface,
    },
    texts: { flex: 1, minWidth: 0, gap: space[4] },
    name: { ...typography.cardTitle, color: color.ink },
    preview: { ...typography.body, color: color.muted },
    previewUnread: { ...typography.bodyBold, color: color.ink },
    meta: { alignItems: "flex-end", gap: space[8] },
    time: { ...typography.footnote, color: color.placeholder },
    dot: { width: size.dot, height: size.dot, borderRadius: radius.pill, backgroundColor: color.accent },
  });
}
