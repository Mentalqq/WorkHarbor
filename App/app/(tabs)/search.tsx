import { EmptyState } from "../../components/EmptyState";
import { TabScreen } from "../../components/TabScreen";
import { useTranslation } from "../../lib/language";

export default function SearchTab() {
  const { t } = useTranslation();
  return (
    <TabScreen title={t("tabs.search")}>
      <EmptyState icon="search" title={t("empty.search.title")} message={t("empty.search.message")} />
    </TabScreen>
  );
}
