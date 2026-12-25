import { useState } from "react";
import { RefreshControl } from "react-native";
import { useTheme } from "../lib/theme";

// An element, not a component: Android wraps the scroll view inside the RefreshControl itself.
export function usePullToRefresh(refresh: () => Promise<unknown>) {
  const theme = useTheme();
  const [refreshing, setRefreshing] = useState(false);

  function onRefresh() {
    setRefreshing(true);
    void refresh().finally(() => setRefreshing(false));
  }

  return (
    <RefreshControl
      refreshing={refreshing}
      onRefresh={onRefresh}
      tintColor={theme.color.accentText}
      colors={[theme.color.accent]}
    />
  );
}
