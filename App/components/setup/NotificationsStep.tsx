import { useSetupFlow } from "../../hooks/use-setup-flow";
import { NotificationsForm } from "../NotificationsForm";

export function NotificationsStep() {
  const flow = useSetupFlow("notifications");
  return <NotificationsForm step={flow.header} submitLabel={flow.submitLabel} onBack={flow.back} onSaved={flow.done} />;
}
