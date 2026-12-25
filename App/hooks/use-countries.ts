import { useCallback, useEffect, useState } from "react";
import { locationsApi } from "../lib/locations-api";
import type { CountryResponse } from "../lib/location-types";

type CountriesState = { status: "loading" } | { status: "error" } | { status: "ready"; countries: CountryResponse[] };

export function useCountries() {
  const [state, setState] = useState<CountriesState>({ status: "loading" });
  const [reloadCount, setReloadCount] = useState(0);

  useEffect(() => {
    let cancelled = false;
    locationsApi
      .getCountries()
      .then((countries) => {
        if (!cancelled) setState(countries.length > 0 ? { status: "ready", countries } : { status: "error" });
      })
      .catch(() => {
        if (!cancelled) setState({ status: "error" });
      });
    return () => {
      cancelled = true;
    };
  }, [reloadCount]);

  const retry = useCallback(() => {
    setState({ status: "loading" });
    setReloadCount((count) => count + 1);
  }, []);

  return {
    countries: state.status === "ready" ? state.countries : null,
    failed: state.status === "error",
    retry,
  };
}
