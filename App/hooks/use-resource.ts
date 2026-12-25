import { useCallback, useEffect, useRef, useState } from "react";

export type Resource<T> =
  | { status: "loading" }
  | { status: "error"; error: unknown }
  | { status: "ready"; data: T; refreshError: unknown };

const loading = { status: "loading" } as const;

// `load` must be referentially stable; a new one starts over.
export function useResource<T>(load: () => Promise<T>) {
  const [entry, setEntry] = useState<{ load: () => Promise<T>; resource: Resource<T> } | null>(null);
  const latest = useRef(0);

  const fetchData = useCallback(async () => {
    const request = ++latest.current;
    try {
      const data = await load();
      if (request === latest.current) setEntry({ load, resource: { status: "ready", data, refreshError: null } });
    } catch (error) {
      if (request !== latest.current) return;
      // A failed refresh keeps what is on screen.
      setEntry((current) =>
        current?.load === load && current.resource.status === "ready"
          ? { load, resource: { ...current.resource, refreshError: error } }
          : { load, resource: { status: "error", error } },
      );
    }
  }, [load]);

  useEffect(() => {
    void fetchData();
  }, [fetchData]);

  const retry = useCallback(() => {
    setEntry(null);
    void fetchData();
  }, [fetchData]);

  const update = useCallback((change: (data: T) => T) => {
    setEntry((current) =>
      current?.resource.status === "ready"
        ? { ...current, resource: { ...current.resource, data: change(current.resource.data) } }
        : current,
    );
  }, []);

  const state: Resource<T> = entry?.load === load ? entry.resource : loading;
  return { state, retry, refresh: fetchData, update };
}
