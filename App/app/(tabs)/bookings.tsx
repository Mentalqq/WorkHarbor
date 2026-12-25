import { router } from "expo-router";
import { useCallback, useState } from "react";
import { BookingCard } from "../../components/booking/BookingCard";
import { EmptyState } from "../../components/EmptyState";
import { FinishSetupCard } from "../../components/FinishSetupCard";
import { PagedList } from "../../components/PagedList";
import { Segmented } from "../../components/Segmented";
import { usePagedList } from "../../hooks/use-paged-list";
import { useRefreshOnFocus } from "../../hooks/use-refresh-on-focus";
import { bookingsApi, type BookingGroup } from "../../lib/bookings-api";
import { useTranslation } from "../../lib/language";
import { useSession } from "../../lib/session";

const groups = ["requests", "upcoming", "past"] as const;

export default function BookingsTab() {
  const { t } = useTranslation();
  const { user } = useSession();
  const [group, setGroup] = useState<BookingGroup>("requests");
  const role = user?.role === "specialist" ? "specialist" : "client";
  const source = useCallback((page: number) => bookingsApi.list(role, group, page), [role, group]);
  const list = usePagedList(source);
  useRefreshOnFocus(list.refresh);

  return (
    <PagedList
      title={t("tabs.bookings")}
      header={
        <>
          {role === "specialist" ? <FinishSetupCard /> : null}
          <Segmented
            options={groups.map((value) => ({ value, label: t(`bookings.${value}`) }))}
            selected={group}
            onSelect={setGroup}
          />
        </>
      }
      list={list}
      keyOf={(booking) => booking.id}
      renderItem={(booking) => <BookingCard booking={booking} onOpen={() => router.push(`/booking/${booking.id}`)} />}
      empty={<EmptyState icon="calendar" title={t("empty.bookings.title")} message={t("empty.bookings.message")} />}
    />
  );
}
