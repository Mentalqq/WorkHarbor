import { useLocalSearchParams } from "expo-router";
import { useCallback } from "react";
import { StyleSheet, View } from "react-native";
import { ChatHeader } from "../../components/chat/ChatHeader";
import { ChatThread } from "../../components/chat/ChatThread";
import { useResource } from "../../hooks/use-resource";
import { bookingsApi } from "../../lib/bookings-api";
import { useTranslation } from "../../lib/language";

export default function ChatRoute() {
  const { t } = useTranslation();
  const { bookingId } = useLocalSearchParams<{ bookingId: string }>();
  // Only names the header; the thread works without it.
  const load = useCallback(() => bookingsApi.get(bookingId), [bookingId]);
  const { state } = useResource(load);
  const name = state.status === "ready" ? state.data.otherParty.fullName : null;

  return (
    <View style={styles.root}>
      <ChatHeader bookingId={bookingId} title={name ?? t("tabs.messages")} />
      <ChatThread bookingId={bookingId} />
    </View>
  );
}

const styles = StyleSheet.create({ root: { flex: 1 } });
