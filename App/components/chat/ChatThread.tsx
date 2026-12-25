import { useMemo } from "react";
import { FlatList, KeyboardAvoidingView, StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { useChat } from "../../hooks/use-chat";
import { ApiError } from "../../lib/http";
import { formatSentAt } from "../../lib/dates";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { space, typography, useTheme, type Theme } from "../../lib/theme";
import { EmptyState } from "../EmptyState";
import { ErrorBanner } from "../ErrorBanner";
import { ErrorState } from "../ErrorState";
import { LoadingView } from "../LoadingView";
import { SecondaryButton } from "../SecondaryButton";
import { Composer } from "./Composer";
import { MessageBubble } from "./MessageBubble";

export function ChatThread({ bookingId }: { bookingId: string }) {
  const { t, language } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.bottom), [theme, insets.bottom]);
  const chat = useChat(bookingId);
  const { thread, outgoing } = chat;

  if (!thread) {
    if (!chat.loadError) return <LoadingView />;
    const gone = chat.loadError instanceof ApiError && chat.loadError.status === 404;
    return <ErrorState error={chat.loadError} message={gone ? t("booking.gone") : undefined} onRetry={chat.reload} />;
  }

  const newestMine = thread.messages.filter((message) => message.isMine).at(-1);
  const lastMine = outgoing.length === 0 ? newestMine?.sequence : undefined;
  const sent = thread.messages.map((message) => {
    const receipt =
      message.sequence === lastMine
        ? ` · ${t(message.sequence <= thread.otherReadSequence ? "chat.read" : "chat.sent")}`
        : "";
    return {
      key: message.clientMessageId,
      body: message.body,
      isMine: message.isMine,
      caption: `${formatSentAt(message.sentAt, language)}${receipt}`,
      failed: false,
      onRetry: undefined,
    };
  });
  const waiting = outgoing.map((item) => ({
    key: item.clientMessageId,
    body: item.body,
    isMine: true,
    caption: t(item.failed ? "chat.failed" : "chat.sending"),
    failed: item.failed,
    onRetry: item.failed ? () => chat.retry(item.clientMessageId) : undefined,
  }));
  // Newest first: an invertted list starts at the bottom and reaches its "end" at the oldest message.
  const rows = [...sent, ...waiting].reverse();

  return (
    <KeyboardAvoidingView style={styles.root} behavior="padding">
      {rows.length === 0 ? (
        <View style={styles.empty}>
          <EmptyState icon="chat" title={t("empty.messages.title")} message={t("chat.empty")} />
        </View>
      ) : (
        <FlatList
          inverted
          data={rows}
          keyExtractor={(row) => row.key}
          renderItem={({ item }) => (
            <MessageBubble
              body={item.body}
              isMine={item.isMine}
              caption={item.caption}
              failed={item.failed}
              onRetry={item.onRetry}
            />
          )}
          contentContainerStyle={styles.list}
          keyboardShouldPersistTaps="handled"
          onEndReached={() => void chat.loadOlder()}
          onEndReachedThreshold={0.3}
          ListFooterComponent={
            chat.olderError ? (
              <SecondaryButton label={t("common.retry")} onPress={() => void chat.loadOlder()} />
            ) : null
          }
        />
      )}
      <View style={styles.bottom}>
        <ErrorBanner message={errorMessage(chat.loadError, t)} />
        {thread.canSend ? <Composer onSend={chat.send} /> : <Text style={styles.closed}>{t("chat.closed")}</Text>}
      </View>
    </KeyboardAvoidingView>
  );
}

function createStyles(theme: Theme, insetBottom: number) {
  const { color } = theme;
  return StyleSheet.create({
    root: { flex: 1, backgroundColor: color.bg },
    empty: { flex: 1 },
    list: { paddingHorizontal: space[16], paddingVertical: space[12], gap: space[10] },
    bottom: { paddingHorizontal: space[16], paddingTop: space[8], paddingBottom: insetBottom + space[12], gap: space[8] },
    closed: { ...typography.body, color: color.muted, textAlign: "center" },
  });
}
