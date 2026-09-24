import { Redirect } from "expo-router";
import { AppStack } from "../../components/AppStack";
import { routes, useSession } from "../../lib/session";

export default function OnboardingLayout() {
  const { status } = useSession();
  if (status === "signedOut") return <Redirect href={routes.signIn} />;
  return <AppStack />;
}
