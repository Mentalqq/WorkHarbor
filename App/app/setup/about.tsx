import { ProfileGate } from "../../components/ProfileGate";
import { AboutForm } from "../../components/setup/AboutForm";

export default function AboutFormRoute() {
  return <ProfileGate>{(profile) => <AboutForm profile={profile} />}</ProfileGate>;
}
