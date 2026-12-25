import { router, useLocalSearchParams } from "expo-router";
import { useTranslation } from "../lib/language";
import { homeFor, useSession } from "../lib/session";
import { setupSteps, stepHref, type SetupStep } from "../lib/setup-steps";

// `mode=edit` (from Settings or the go-live list) returns to the caller instead of walking on.
export function useSetupFlow(step: SetupStep) {
  const { t } = useTranslation();
  const { user } = useSession();
  const { mode } = useLocalSearchParams<{ mode?: string }>();
  const editing = mode === "edit";
  const index = setupSteps.indexOf(step);

  function back() {
    if (router.canGoBack()) router.back();
    else router.replace(homeFor(user));
  }

  function done() {
    const next = setupSteps[index + 1];
    if (editing || !next) back();
    else router.push(stepHref(next));
  }

  return {
    header: editing ? null : { current: index + 1, total: setupSteps.length },
    submitLabel: editing ? t("common.save") : t("common.continue"),
    back,
    done,
  };
}
