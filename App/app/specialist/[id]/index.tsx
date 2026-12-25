import { useLocalSearchParams } from "expo-router";
import { useCallback } from "react";
import { ErrorState } from "../../../components/ErrorState";
import { LoadingView } from "../../../components/LoadingView";
import { PublicProfileView } from "../../../components/search/PublicProfileView";
import { useRefreshOnFocus } from "../../../hooks/use-refresh-on-focus";
import { useResource } from "../../../hooks/use-resource";
import { ApiError } from "../../../lib/http";
import { useTranslation } from "../../../lib/language";
import { searchApi } from "../../../lib/search-api";

export default function SpecialistRoute() {
  const { t } = useTranslation();
  const { id } = useLocalSearchParams<{ id: string }>();
  const load = useCallback(() => searchApi.getProfile(id), [id]);
  const profile = useResource(load);
  useRefreshOnFocus(profile.refresh);

  if (profile.state.status === "loading") return <LoadingView />;
  if (profile.state.status === "error") {
    const gone = profile.state.error instanceof ApiError && profile.state.error.status === 404;
    return (
      <ErrorState
        error={profile.state.error}
        message={gone ? t("specialist.gone") : undefined}
        onRetry={profile.retry}
      />
    );
  }

  return <PublicProfileView profile={profile.state.data} refresh={profile.refresh} update={profile.update} />;
}
