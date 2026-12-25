import { useCallback, useEffect, useState } from "react";
import { locationsApi } from "../lib/locations-api";
import { ApiError } from "../lib/http";
import { useTranslation } from "../lib/language";
import { useSession } from "../lib/session";
import { useSpecialist } from "../lib/specialist";
import { specialistApi } from "../lib/specialist-api";
import { useAction } from "./use-action";

// Creates the profile in the city under the saved pin; `needsCity` when that pin matches none.
export function useCreateProfile() {
  const { user } = useSession();
  const { language } = useTranslation();
  const { setProfile, refresh } = useSpecialist();
  const { busy, error, run } = useAction();
  const [needsCity, setNeedsCity] = useState(false);
  const latitude = user?.location?.latitude ?? null;
  const longitude = user?.location?.longitude ?? null;

  const create = useCallback(
    async (cityId: string) => {
      try {
        setProfile(await specialistApi.createProfile(cityId));
      } catch (failure) {
        if (!(failure instanceof ApiError) || failure.status !== 409) throw failure;
        await refresh();
      }
    },
    [setProfile, refresh],
  );

  const createFromLocation = useCallback(
    () =>
      run(async () => {
        const match =
          latitude === null || longitude === null
            ? null
            : await locationsApi.reverseGeocode(latitude, longitude, language).catch(() => null);
        if (match?.cityId) await create(match.cityId);
        else setNeedsCity(true);
      }),
    [run, latitude, longitude, language, create],
  );

  useEffect(() => {
    void createFromLocation();
  }, [createFromLocation]);

  return {
    needsCity,
    busy,
    error,
    retry: () => void createFromLocation(),
    chooseCity: (cityId: string) => void run(() => create(cityId)),
  };
}
