import { EmptyState } from "../../components/EmptyState";
import { FinishSetupCard } from "../../components/FinishSetupCard";
import { TabScreen } from "../../components/TabScreen";
import { useTranslation } from "../../lib/language";
import { useSession } from "../../lib/session";

export default function BookingsTab() {
  const { t } = useTranslation();
  const { user } = useSession();
  return (
    <TabScreen title={t("tabs.bookings")}>
      {user?.role === "specialist" ? <FinishSetupCard /> : null}
      <EmptyState icon="calendar" title={t("empty.bookings.title")} message={t("empty.bookings.message")} />
    </TabScreen>
  );
}
