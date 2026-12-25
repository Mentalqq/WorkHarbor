import type { ReactNode } from "react";
import { useAction } from "../hooks/use-action";
import { errorMessage } from "../lib/errors";
import { useTranslation } from "../lib/language";
import { useSession } from "../lib/session";
import { ErrorBanner } from "./ErrorBanner";
import { ErrorState } from "./ErrorState";
import { LoadingView } from "./LoadingView";
import { SecondaryButton } from "./SecondaryButton";

// Holds back the whole navigator: a route mounted while restoring would send requests without a token.
export function SessionGate({ children }: { children: ReactNode }) {
  const { t } = useTranslation();
  const session = useSession();
  const leaving = useAction();

  if (session.status === "loading") return <LoadingView />;
  if (session.status !== "unreachable") return children;

  return (
    <ErrorState error={session.error} onRetry={session.retryRestore}>
      <SecondaryButton
        label={t("settings.signOut")}
        onPress={() => void leaving.run(session.signOut)}
        loading={leaving.busy}
      />
      <ErrorBanner message={errorMessage(leaving.error, t)} />
    </ErrorState>
  );
}
