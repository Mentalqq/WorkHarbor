import { Redirect, router } from "expo-router";
import { NotificationsForm } from "../components/NotificationsForm";
import { useTranslation } from "../lib/language";
import { homeFor, routes, useSession } from "../lib/session";

export default function NotificationSettings() {
  const { t } = useTranslation();
  const { status, user } = useSession();
  if (status === "signedOut") return <Redirect href={routes.signIn} />;
  if (!user) return null;

  const back = () => (router.canGoBack() ? router.back() : router.replace(homeFor(user)));

  return <NotificationsForm step={null} submitLabel={t("common.save")} onBack={back} onSaved={back} />;
}
