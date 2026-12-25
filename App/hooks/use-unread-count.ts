import { useCallback, useState } from "react";
import { conversationsApi } from "../lib/conversations-api";
import { usePolling } from "./use-polling";

const UNREAD_POLL_MS = 30_000;

export function useUnreadCount() {
  const [count, setCount] = useState(0);
  const refresh = useCallback(async () => {
    // A failed count keeps the last badge.
    await conversationsApi.unreadCount().then(
      (result) => setCount(result.count),
      () => undefined,
    );
  }, []);

  usePolling(refresh, UNREAD_POLL_MS);

  return { count, refresh };
}
