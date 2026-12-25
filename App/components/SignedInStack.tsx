import { Redirect } from "expo-router";
import { destinationFor, homeFor, routes, useSession } from "../lib/session";
import { AppStack } from "./AppStack";

// Layout for every route outside the tabs that needs a registered user.
export function SignedInStack() {
  const { status, user } = useSession();
  if (status === "signedOut") return <Redirect href={routes.signIn} />;
  if (!user) return null;
  if (destinationFor(user) !== homeFor(user)) return <Redirect href={destinationFor(user)} />;
  return <AppStack />;
}
