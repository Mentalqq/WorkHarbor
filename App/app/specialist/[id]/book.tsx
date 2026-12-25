import { useLocalSearchParams } from "expo-router";
import { useCallback } from "react";
import { BookingForm } from "../../../components/booking/BookingForm";
import { ErrorState } from "../../../components/ErrorState";
import { LoadingView } from "../../../components/LoadingView";
import { useResource } from "../../../hooks/use-resource";
import { searchApi } from "../../../lib/search-api";

export default function BookRoute() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const load = useCallback(() => searchApi.getProfile(id), [id]);
  const profile = useResource(load);

  if (profile.state.status === "error") return <ErrorState error={profile.state.error} onRetry={profile.retry} />;
  if (profile.state.status === "loading") return <LoadingView />;

  return <BookingForm profile={profile.state.data} />;
}
