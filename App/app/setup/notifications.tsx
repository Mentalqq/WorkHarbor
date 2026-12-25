import { ProfileGate } from "../../components/ProfileGate";
import { NotificationsStep } from "../../components/setup/NotificationsStep";

export default function NotificationsStepRoute() {
  return <ProfileGate>{() => <NotificationsStep />}</ProfileGate>;
}
