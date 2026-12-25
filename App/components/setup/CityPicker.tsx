import { useCallback, useState } from "react";
import { usePlaceSearch } from "../../hooks/use-place-search";
import { useTranslation } from "../../lib/language";
import { locationsApi, type NamedPlace } from "../../lib/locations-api";
import { translateLocationName } from "../../lib/locationTranslations";
import { NavRow } from "../NavRow";
import { OptionSheet } from "../OptionSheet";
import { PrimaryButton } from "../PrimaryButton";

type Props = { countryCode: string; busy: boolean; onChoose: (cityId: string) => void };

export function CityPicker({ countryCode, busy, onChoose }: Props) {
  const { t } = useTranslation();
  const [region, setRegion] = useState<NamedPlace | null>(null);
  const [city, setCity] = useState<NamedPlace | null>(null);
  const [open, setOpen] = useState<"region" | "city" | null>(null);

  const searchRegions = useCallback((q: string) => locationsApi.searchRegions(countryCode, q), [countryCode]);
  const searchCities = useCallback(
    (q: string) => (region ? locationsApi.searchCities(region.id, q) : Promise.resolve([])),
    [region],
  );
  const regions = usePlaceSearch(searchRegions);
  const cities = usePlaceSearch(searchCities);
  const active = open === "city" ? cities : regions;

  const label = (place: NamedPlace | null) =>
    place ? translateLocationName(place.id, place.name) : t("setup.city.choose");

  function select(id: string) {
    const place = active.places.find((candidate) => candidate.id === id) ?? null;
    if (open === "region") {
      setRegion(place);
      setCity(null);
    } else {
      setCity(place);
    }
    setOpen(null);
  }

  return (
    <>
      <NavRow
        icon="pin"
        title={t("setup.city.region")}
        value={label(region)}
        onPress={() => {
          regions.load();
          setOpen("region");
        }}
      />
      {region ? (
        <NavRow
          icon="pin"
          title={t("setup.city.city")}
          value={label(city)}
          onPress={() => {
            cities.load();
            setOpen("city");
          }}
        />
      ) : null}
      <PrimaryButton
        label={t("common.continue")}
        onPress={() => {
          if (city) onChoose(city.id);
        }}
        disabled={!city}
        loading={busy}
      />
      <OptionSheet
        visible={open !== null}
        title={t(open === "city" ? "setup.city.city" : "setup.city.region")}
        options={active.places.map((place) => ({ value: place.id, label: label(place) }))}
        selected={(open === "city" ? city : region)?.id ?? null}
        onSelect={select}
        onClose={() => setOpen(null)}
        onQueryChange={active.changeQuery}
        emptyMessage={active.failed ? t("common.searchError") : undefined}
      />
    </>
  );
}
