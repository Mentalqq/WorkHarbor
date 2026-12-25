import { router } from "expo-router";
import { useAction } from "../hooks/use-action";
import { errorMessage } from "../lib/errors";
import { useTranslation } from "../lib/language";
import { stepHref, type SetupStep } from "../lib/setup-steps";
import { useSpecialist } from "../lib/specialist";
import { specialistApi } from "../lib/specialist-api";
import { ErrorBanner } from "./ErrorBanner";
import { ErrorState } from "./ErrorState";
import type { IconName } from "./Icon";
import { LoadingView } from "./LoadingView";
import { NavRow } from "./NavRow";
import { ToggleRow } from "./ToggleRow";

const links = [
  { step: "about", icon: "user", title: "setup.about.title" },
  { step: "services", icon: "briefcase", title: "setup.services.title" },
  { step: "payments", icon: "card", title: "setup.payments.title" },
  { step: "hours", icon: "clock", title: "setup.hours.title" },
] as const satisfies readonly { step: SetupStep; icon: IconName; title: string }[];

export function SettingsSpecialist() {
  const { t } = useTranslation();
  const { state, reload, setProfile } = useSpecialist();
  const { busy, error, run } = useAction();

  if (state.status === "loading") return <LoadingView />;
  if (state.status === "error") return <ErrorState error={state.error} onRetry={reload} />;

  const finish = <NavRow icon="checkCircle" title={t("finish.title")} onPress={() => router.push("/setup")} />;
  if (state.status === "missing") return finish;

  const { profile } = state;

  return (
    <>
      {profile.status === "draft" ? finish : null}
      {profile.status === "live" ? (
        <>
          <ToggleRow
            icon="globe"
            title={t("settings.visible")}
            subtitle={t("settings.visibleHint")}
            value={!profile.isHidden}
            disabled={busy}
            onValueChange={(visible) => void run(async () => setProfile(await specialistApi.setVisibility(!visible)))}
          />
          <ErrorBanner message={errorMessage(error, t)} />
        </>
      ) : null}
      {links.map((link) => (
        <NavRow
          key={link.step}
          icon={link.icon}
          title={t(link.title)}
          onPress={() => router.push(stepHref(link.step, true))}
        />
      ))}
    </>
  );
}
