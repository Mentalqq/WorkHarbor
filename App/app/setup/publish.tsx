import { ProfileGate } from "../../components/ProfileGate";
import { GoLive } from "../../components/setup/GoLive";

export default function GoLiveRoute() {
  return <ProfileGate>{(profile) => <GoLive profile={profile} />}</ProfileGate>;
}
