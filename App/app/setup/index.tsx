import { Redirect } from "expo-router";
import { ErrorState } from "../../components/ErrorState";
import { LoadingView } from "../../components/LoadingView";
import { CreateProfile } from "../../components/setup/CreateProfile";
import { resumeStep, stepHref } from "../../lib/setup-steps";
import { useSpecialist } from "../../lib/specialist";

export default function SetupStart() {
  const { state, reload } = useSpecialist();

  if (state.status === "loading") return <LoadingView />;
  if (state.status === "error") return <ErrorState error={state.error} onRetry={reload} />;
  if (state.status === "missing") return <CreateProfile />;

  const { status, steps } = state.profile;
  return <Redirect href={stepHref(status === "live" ? "publish" : resumeStep(steps))} />;
}
