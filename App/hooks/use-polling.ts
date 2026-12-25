import { useFocusEffect } from "expo-router";
import { useCallback } from "react";
import { AppState } from "react-native";

// Runs `task` at once and then every `intervalMs` after it finishes, only while focused and in the foreground.
export function usePolling(task: () => Promise<void>, intervalMs: number) {
  useFocusEffect(
    useCallback(() => {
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
        if (!stopped && active) timer = setTimeout(() => void run(), intervalMs);
      }

      const subscription = AppState.addEventListener("change", (next) => {
        active = next === "active";
        if (active) void run();
        else clearTimeout(timer);
      });
      void run();

      return () => {
        stopped = true;
        clearTimeout(timer);
        subscription.remove();
      };
    }, [task, intervalMs]),
  );
}
