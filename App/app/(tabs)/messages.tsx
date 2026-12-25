import { EmptyState } from "../../components/EmptyState";
import { TabScreen } from "../../components/TabScreen";
import { useTranslation } from "../../lib/language";

export default function MessagesTab() {
  const { t } = useTranslation();
  return (
    <TabScreen title={t("tabs.messages")}>
      <EmptyState icon="chat" title={t("empty.messages.title")} message={t("empty.messages.message")} />
    </TabScreen>
  );
}
