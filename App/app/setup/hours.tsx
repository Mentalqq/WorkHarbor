import { ProfileGate } from "../../components/ProfileGate";
import { HoursForm } from "../../components/setup/HoursForm";

export default function HoursFormRoute() {
  return <ProfileGate>{(profile) => <HoursForm profile={profile} />}</ProfileGate>;
}
