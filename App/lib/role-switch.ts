import { accountApi } from "./account-api";
import { ApiError } from "./http";
import type { CurrentUserResponse } from "./account-types";
import { specialistApi } from "./specialist-api";

// Asks the server, not the cached state: a wrong "no" would leave a client listed as a specialist.
export async function isListedInSearch(): Promise<boolean> {
  try {
    const profile = await specialistApi.getProfile();
    return profile.status === "live" && !profile.isHidden;
  } catch (error) {
    if (error instanceof ApiError && error.status === 404) return false;
    throw error;
  }
}

// Order matters: a failed hide must leave the role unchanged.
export async function hideThenBecomeClient(): Promise<CurrentUserResponse> {
  await specialistApi.setVisibility(true);
  return accountApi.updateRole("client");
}
