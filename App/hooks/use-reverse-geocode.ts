import { useEffect, useState } from "react";
import { api, ApiError, type ReverseGeocodeResponse } from "../lib/api";
import type { Language } from "../lib/i18n";
import { pinKeyOf, type Pin } from "../lib/location-draft";

const REVERSE_DEBOUNCE_MS = 500;

type Outcome = { kind: "ok"; data: ReverseGeocodeResponse } | { kind: "notFound" } | { kind: "failed" };

export type ReverseLookup = Outcome | { kind: "loading" } | null;

export function useReverseGeocode(pin: Pin | null, language: Language): ReverseLookup {
  const [resolution, setResolution] = useState<{ key: string; outcome: Outcome } | null>(null);
  const resolutionKey = pin ? `${pinKeyOf(pin)}|${language}` : null;

  useEffect(() => {
    if (!pin || !resolutionKey) return undefined;
    let cancelled = false;
    const timer = setTimeout(async () => {
      let outcome: Outcome;
      try {
        outcome = { kind: "ok", data: await api.reverseGeocode(pin.latitude, pin.longitude, language) };
      } catch (failure) {
        outcome = failure instanceof ApiError && failure.status === 404 ? { kind: "notFound" } : { kind: "failed" };
      }
      if (!cancelled) setResolution({ key: resolutionKey, outcome });
    }, REVERSE_DEBOUNCE_MS);
    return () => {
      cancelled = true;
      clearTimeout(timer);
    };
  }, [pin, resolutionKey, language]);

  if (!pin) return null;
  return resolution?.key === resolutionKey ? resolution.outcome : { kind: "loading" };
}
