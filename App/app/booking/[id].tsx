import { useLocalSearchParams } from "expo-router";
import { useCallback } from "react";
import { BookingDetail } from "../../components/booking/BookingDetail";
import { ErrorState } from "../../components/ErrorState";
import { LoadingView } from "../../components/LoadingView";
import { useRefreshOnFocus } from "../../hooks/use-refresh-on-focus";
import { useResource } from "../../hooks/use-resource";
import { ApiError } from "../../lib/http";
import { bookingsApi } from "../../lib/bookings-api";
import { useTranslation } from "../../lib/language";

export default function BookingRoute() {
  const { t } = useTranslation();
  const { id } = useLocalSearchParams<{ id: string }>();
  const load = useCallback(() => bookingsApi.get(id), [id]);
  const { state, retry, refresh } = useResource(load);
  useRefreshOnFocus(refresh);

  if (state.status === "loading") return <LoadingView />;
  if (state.status === "error") {
    const gone = state.error instanceof ApiError && state.error.status === 404;
    return <ErrorState error={state.error} message={gone ? t("booking.gone") : undefined} onRetry={retry} />;
  }

  return <BookingDetail booking={state.data} refresh={refresh} refreshError={state.refreshError} />;
}
