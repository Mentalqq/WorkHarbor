import { useFocusEffect } from "expo-router";
import { useCallback } from "react";
import { AppState } from "react-native";

// Runs `task` every `intervalMs` after it finishes, only while focused and in the foreground; `null` turns it off.
export function usePolling(task: () => Promise<void>, intervalMs: number | null, runAtOnce = true) {
  useFocusEffect(
    useCallback(() => {
      if (intervalMs === null) return undefined;
      const delay = intervalMs;
      let stopped = false;
      let running = false;
      let timer: ReturnType<typeof setTimeout> | undefined;
      let active = AppState.currentState !== "background" && AppState.currentState !== "inactive";

      async function run() {
        clearTimeout(timer);
        if (running || stopped || !active) return;
        running = true;
        await task().catch(() => undefined);
        running = false;
        if (!stopped && active) timer = setTimeout(() => void run(), delay);
      }

      const subscription = AppState.addEventListener("change", (next) => {
        active = next === "active";
        if (active) void run();
        else clearTimeout(timer);
      });
      if (runAtOnce) void run();
      else timer = setTimeout(() => void run(), delay);

      return () => {
        stopped = true;
        clearTimeout(timer);
        subscription.remove();
      };
    }, [task, intervalMs, runAtOnce]),
  );
}
