import { useCallback, useRef, useState } from "react";
import { searchApi } from "../lib/search-api";

// Optimistic: `apply` shows the new value at once and puts the old one back when the server refuses.
export function useSaveToggle(apply: (id: string, saved: boolean) => void) {
  const [error, setError] = useState<unknown>(null);
  const pending = useRef(new Set<string>());

  const toggle = useCallback(
    async (id: string, saved: boolean) => {
      if (pending.current.has(id)) return;
      pending.current.add(id);
      setError(null);
      apply(id, saved);
      try {
        await searchApi.setSaved(id, saved);
      } catch (failure) {
        apply(id, !saved);
        setError(failure);
      } finally {
        pending.current.delete(id);
      }
    },
    [apply],
  );

  return { toggle, error };
}
