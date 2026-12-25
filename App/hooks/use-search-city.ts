import { useCallback, useEffect, useState } from "react";
import { api } from "../lib/api";
import { cityStorage } from "../lib/city-storage";
import { useTranslation } from "../lib/language";
import type { NamedPlace } from "../lib/locations-api";
import { useSession } from "../lib/session";

type CityState = { status: "loading" } | { status: "pick" } | { status: "ready"; city: NamedPlace };

// The remembered city, else the one under the saved pin, else the user picks.
export function useSearchCity() {
  const { user } = useSession();
  const { language } = useTranslation();
  const [state, setState] = useState<CityState>({ status: "loading" });
  const userId = user?.id ?? null;
  const latitude = user?.location?.latitude ?? null;
  const longitude = user?.location?.longitude ?? null;

  const choose = useCallback(
    (city: NamedPlace) => {
      setState({ status: "ready", city });
      if (userId) void cityStorage.save(userId, city).catch(() => undefined);
    },
    [userId],
  );

  useEffect(() => {
    if (!userId) return undefined;
    let cancelled = false;
    void (async () => {
      const stored = await cityStorage.load(userId).catch(() => null);
      if (stored) {
        if (!cancelled) setState({ status: "ready", city: stored });
        return;
      }
      const match =
        latitude === null || longitude === null
          ? null
          : await api.reverseGeocode(latitude, longitude, language).catch(() => null);
      if (cancelled) return;
      if (match?.cityId && match.cityName) choose({ id: match.cityId, name: match.cityName });
      else setState({ status: "pick" });
    })();
    return () => {
      cancelled = true;
    };
  }, [userId, latitude, longitude, language, choose]);

  return { state, choose };
}
