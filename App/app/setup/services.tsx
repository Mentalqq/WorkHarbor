import { ProfileGate } from "../../components/ProfileGate";
import { ServicesForm } from "../../components/setup/ServicesForm";

export default function ServicesFormRoute() {
  return <ProfileGate>{(profile) => <ServicesForm profile={profile} />}</ProfileGate>;
}
