import { useFocusEffect } from "expo-router";
import { useCallback, useRef } from "react";

// The first focus is the initial load's job.
export function useRefreshOnFocus(refresh: () => Promise<unknown>) {
  const focused = useRef(false);

  useFocusEffect(
    useCallback(() => {
      if (focused.current) void refresh();
      focused.current = true;
    }, [refresh]),
  );
}
