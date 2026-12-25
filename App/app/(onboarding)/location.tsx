import { router } from "expo-router";
import { useMemo } from "react";
import { StyleSheet, View } from "react-native";
import { AddressSearchSheet } from "../../components/AddressSearchSheet";
import { AddressCard } from "../../components/location/AddressCard";
import { AddressSearchBar } from "../../components/location/AddressSearchBar";
import { LocateButton } from "../../components/location/LocateButton";
import { MapArea } from "../../components/location/MapArea";
import { StepHeader } from "../../components/StepHeader";
import { useAddressSearch } from "../../hooks/use-address-search";
import { useCountries } from "../../hooks/use-countries";
import { useLocate } from "../../hooks/use-locate";
import { useMapPin } from "../../hooks/use-map-pin";
import { useReverseGeocode } from "../../hooks/use-reverse-geocode";
import type { AddressSearchResult } from "../../lib/location-types";
import { pickStartCountry } from "../../lib/geo";
import { useTranslation } from "../../lib/language";
import { buildDraft, encodeDraft } from "../../lib/location-draft";
import { registrationStep, routes, useSession } from "../../lib/session";
import { useStyles, type Theme } from "../../lib/theme";

const LOCATE_ZOOM = 17;
const SEARCH_RESULT_ZOOM = 17;

export default function LocationStep() {
  const { language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { user } = useSession();
  const { countries, failed: countriesFailed, retry } = useCountries();
  const { pin, flyTo, placePin, handleMoveEnd } = useMapPin();
  const lookup = useReverseGeocode(pin, language);
  const search = useAddressSearch(language);
  const { locating, notice, locate } = useLocate((latitude, longitude) => placePin(latitude, longitude, LOCATE_ZOOM));
  const phone = user?.phone ?? null;
  const initialView = useMemo(() => {
    const start = countries ? pickStartCountry(countries, phone) : null;
    return start ? { latitude: start.latitude, longitude: start.longitude, zoom: start.defaultZoom } : null;
  }, [countries, phone]);

  if (!user) return null;

  const draft = lookup?.kind === "ok" && pin && countries ? buildDraft(lookup.data, countries, pin) : null;

  function chooseResult(result: AddressSearchResult) {
    search.closeSheet();
    placePin(result.latitude, result.longitude, SEARCH_RESULT_ZOOM);
  }

  return (
    <View style={styles.root}>
      <StepHeader
        step={registrationStep(user.provider, "location")}
        onBack={() => (router.canGoBack() ? router.back() : router.replace(routes.role))}
      />

      <MapArea
        initialView={initialView}
        loadFailed={countriesFailed}
        onRetry={retry}
        flyTo={flyTo}
        onMoveEnd={handleMoveEnd}
        pinned={pin !== null}
      >
        <AddressSearchBar
          query={search.query}
          onChangeQuery={search.changeQuery}
          onSubmit={() => void search.submit()}
          searching={search.searching}
          tooShort={search.tooShort}
        />
        <LocateButton locating={locating} onPress={() => void locate()} />
      </MapArea>

      <AddressCard
        lookup={lookup}
        draft={draft}
        locateNotice={notice}
        onContinue={() => {
          if (draft) router.push({ pathname: routes.locationConfirm, params: { draft: encodeDraft(draft) } });
        }}
      />

      <AddressSearchSheet
        visible={search.sheetOpen}
        results={search.results}
        failed={search.failed}
        onSelect={chooseResult}
        onClose={search.closeSheet}
      />
    </View>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    root: { flex: 1, backgroundColor: theme.color.bg },
  });
}
