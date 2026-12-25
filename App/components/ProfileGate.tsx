import { Redirect } from "expo-router";
import type { ReactNode } from "react";
import { useSpecialist } from "../lib/specialist";
import type { SpecialistProfile } from "../lib/specialist-api";
import { ErrorState } from "./ErrorState";
import { LoadingView } from "./LoadingView";

export function ProfileGate({ children }: { children: (profile: SpecialistProfile) => ReactNode }) {
  const { state, reload } = useSpecialist();

  if (state.status === "loading") return <LoadingView />;
  if (state.status === "error") return <ErrorState error={state.error} onRetry={reload} />;
  if (state.status === "missing") return <Redirect href="/setup" />;
  return children(state.profile);
}
