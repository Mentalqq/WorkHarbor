import { ProfileGate } from "../../components/ProfileGate";
import { PaymentsForm } from "../../components/setup/PaymentsForm";

export default function PaymentsFormRoute() {
  return <ProfileGate>{(profile) => <PaymentsForm profile={profile} />}</ProfileGate>;
}
