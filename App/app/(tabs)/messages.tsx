import { router } from "expo-router";
import { ConversationRow } from "../../components/chat/ConversationRow";
import { EmptyState } from "../../components/EmptyState";
import { PagedList } from "../../components/PagedList";
import { usePagedList } from "../../hooks/use-paged-list";
import { useRefreshOnFocus } from "../../hooks/use-refresh-on-focus";
import { conversationsApi } from "../../lib/conversations-api";
import { useTranslation } from "../../lib/language";

export default function MessagesTab() {
  const { t } = useTranslation();
  const list = usePagedList(conversationsApi.list);
  useRefreshOnFocus(list.refresh);

  return (
    <PagedList
      title={t("tabs.messages")}
      header={null}
      list={list}
      keyOf={(conversation) => conversation.bookingId}
      renderItem={(conversation) => (
        <ConversationRow conversation={conversation} onOpen={() => router.push(`/chat/${conversation.bookingId}`)} />
      )}
      empty={<EmptyState icon="chat" title={t("empty.messages.title")} message={t("empty.messages.message")} />}
    />
  );
}
