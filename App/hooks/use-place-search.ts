import { useCallback, useEffect, useRef, useState } from "react";
import type { NamedPlace } from "../lib/locations-api";

const DEBOUNCE_MS = 300;

export function usePlaceSearch(search: (query: string) => Promise<NamedPlace[]>) {
  const [places, setPlaces] = useState<NamedPlace[]>([]);
  const [failed, setFailed] = useState(false);
  const latest = useRef(0);
  const timer = useRef<ReturnType<typeof setTimeout> | null>(null);

  const run = useCallback(
    async (query: string) => {
      const request = ++latest.current;
      try {
        const found = await search(query);
        if (request !== latest.current) return;
        setPlaces(found);
        setFailed(false);
      } catch {
        if (request !== latest.current) return;
        setPlaces([]);
        setFailed(true);
      }
    },
    [search],
  );

  useEffect(
    () => () => {
      if (timer.current) clearTimeout(timer.current);
    },
    [],
  );

  const changeQuery = useCallback(
    (query: string) => {
      if (timer.current) clearTimeout(timer.current);
      timer.current = setTimeout(() => void run(query), DEBOUNCE_MS);
    },
    [run],
  );

  return { places, failed, load: () => void run(""), changeQuery };
}
