import { router } from "expo-router";
import { useCallback, type ReactNode } from "react";
import { StyleSheet, Text } from "react-native";
import { usePagedList } from "../../hooks/use-paged-list";
import { useRefreshOnFocus } from "../../hooks/use-refresh-on-focus";
import { useResource } from "../../hooks/use-resource";
import { useSaveToggle } from "../../hooks/use-save-toggle";
import { errorMessage } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import type { Page } from "../../lib/paging";
import type { SpecialistSummary } from "../../lib/search-api";
import { specialistApi } from "../../lib/specialist-api";
import { typography, useStyles, type Theme } from "../../lib/theme";
import { tradeNames } from "../../lib/trade-names";
import { EmptyState } from "../EmptyState";
import { ErrorBanner } from "../ErrorBanner";
import { PagedList } from "../PagedList";
import { SpecialistCard } from "./SpecialistCard";

type Props = {
  source: (page: number) => Promise<Page<SpecialistSummary>>;
  header: ReactNode;
  countKey: "search.count" | "search.savedCount";
  emptyTitle: string;
  emptyMessage: string;
};

export function SpecialistList({ source, header, countKey, emptyTitle, emptyMessage }: Props) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const list = usePagedList(source);
  // Trade names are decoration: a failure costs that line only.
  const trades = useResource(specialistApi.getTrades);
  const { update } = list;
  const apply = useCallback(
    (id: string, isSaved: boolean) =>
      update((page) => ({ ...page, items: page.items.map((item) => (item.id === id ? { ...item, isSaved } : item)) })),
    [update],
  );
  const save = useSaveToggle(apply);
  useRefreshOnFocus(list.refresh);
  const catalog = trades.state.status === "ready" ? trades.state.data : [];

  return (
    <PagedList
      title={t("tabs.search")}
      header={
        <>
          {header}
          {list.state.status === "ready" ? (
            <Text style={styles.count}>{t(countKey, { count: list.state.data.total })}</Text>
          ) : null}
          <ErrorBanner message={errorMessage(save.error, t)} />
        </>
      }
      list={list}
      keyOf={(item) => item.id}
      renderItem={(item) => (
        <SpecialistCard
          specialist={item}
          trades={tradeNames(catalog, item.tradeIds, language)}
          onOpen={() => router.push(`/specialist/${item.id}`)}
          onToggleSaved={(saved) => void save.toggle(item.id, saved)}
        />
      )}
      empty={<EmptyState icon="search" title={emptyTitle} message={emptyMessage} />}
    />
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    count: { ...typography.label, color: theme.color.muted },
  });
}
