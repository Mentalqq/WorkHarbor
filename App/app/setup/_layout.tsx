import { Redirect } from "expo-router";
import { AppStack } from "../../components/AppStack";
import { destinationFor, homeFor, routes, useSession } from "../../lib/session";

export default function SetupLayout() {
  const { status, user } = useSession();
  if (status === "signedOut") return <Redirect href={routes.signIn} />;
  if (!user) return null;
  if (destinationFor(user) !== homeFor(user)) return <Redirect href={destinationFor(user)} />;
  if (user.role !== "specialist") return <Redirect href={homeFor(user)} />;
  return <AppStack />;
}
