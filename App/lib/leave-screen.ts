import { router } from "expo-router";
import type { CurrentUserResponse } from "./account-types";
import { homeFor } from "./session";

export function leaveScreen(user: CurrentUserResponse | null) {
  if (router.canGoBack()) router.back();
  else router.replace(homeFor(user));
}
