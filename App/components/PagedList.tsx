import { useMemo, type ReactElement, type ReactNode } from "react";
import { FlatList, StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import type { usePagedList } from "../hooks/use-paged-list";
import { usePullToRefresh } from "../hooks/use-pull-to-refresh";
import { errorMessage } from "../lib/errors";
import { useTranslation } from "../lib/language";
import { space, typography, useTheme, type Theme } from "../lib/theme";
import { ErrorBanner } from "./ErrorBanner";
import { ErrorState } from "./ErrorState";
import { LoadingView } from "./LoadingView";
import { SecondaryButton } from "./SecondaryButton";

type Props<T> = {
  title: string;
  header: ReactNode;
  list: ReturnType<typeof usePagedList<T>>;
  keyOf: (item: T) => string;
  renderItem: (item: T) => ReactElement;
  empty: ReactElement;
};

export function PagedList<T>({ title, header, list, keyOf, renderItem, empty }: Props<T>) {
  const { t } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.top), [theme, insets.top]);
  const refreshControl = usePullToRefresh(list.refresh);
  const { state, page, pages, setPage } = list;

  return (
    <FlatList
      style={styles.root}
      contentContainerStyle={styles.content}
      keyboardShouldPersistTaps="handled"
      refreshControl={refreshControl}
      data={state.status === "ready" ? state.data.items : []}
      keyExtractor={keyOf}
      renderItem={({ item }) => renderItem(item)}
      ListHeaderComponent={
        <View style={styles.header}>
          <Text accessibilityRole="header" style={styles.title}>
            {title}
          </Text>
          {header}
          {state.status === "ready" ? <ErrorBanner message={errorMessage(state.refreshError, t)} /> : null}
        </View>
      }
      ListEmptyComponent={
        state.status === "loading" ? (
          <LoadingView />
        ) : state.status === "error" ? (
          <ErrorState error={state.error} onRetry={list.retry} />
        ) : (
          empty
        )
      }
      ListFooterComponent={
        pages !== null && pages > 1 ? (
          <View style={styles.pager}>
            <SecondaryButton label={t("pages.previous")} onPress={() => setPage(page - 1)} disabled={page <= 1} />
            <Text style={styles.page}>{t("pages.status", { page, pages })}</Text>
            <SecondaryButton label={t("pages.next")} onPress={() => setPage(page + 1)} disabled={page >= pages} />
          </View>
        ) : null
      }
    />
  );
}

function createStyles(theme: Theme, insetTop: number) {
  return StyleSheet.create({
    root: { flex: 1, backgroundColor: theme.color.bg },
    content: {
      flexGrow: 1,
      paddingHorizontal: space[20],
      paddingTop: insetTop + space[20],
      paddingBottom: space[28],
      gap: space[10],
    },
    header: { gap: space[12] },
    title: { ...typography.display, color: theme.color.ink },
    pager: { flexDirection: "row", alignItems: "center", justifyContent: "space-between", gap: space[10] },
    page: { ...typography.body, color: theme.color.muted },
  });
}
