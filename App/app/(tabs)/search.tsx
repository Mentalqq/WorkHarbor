import { useCallback, useState, type ReactNode } from "react";
import { LoadingView } from "../../components/LoadingView";
import { NavRow } from "../../components/NavRow";
import { SecondaryButton } from "../../components/SecondaryButton";
import { Segmented } from "../../components/Segmented";
import { CityPicker } from "../../components/setup/CityPicker";
import { FiltersSheet } from "../../components/search/FiltersSheet";
import { SpecialistList } from "../../components/search/SpecialistList";
import { TabScreen } from "../../components/TabScreen";
import { useSearchCity } from "../../hooks/use-search-city";
import { useTranslation } from "../../lib/language";
import type { NamedPlace } from "../../lib/locations-api";
import { translateLocationName } from "../../lib/locationTranslations";
import { noFilters, searchApi, type SearchFilters } from "../../lib/search-api";
import { useSession } from "../../lib/session";

export default function SearchTab() {
  const { t } = useTranslation();
  const { user } = useSession();
  const { state, choose } = useSearchCity();
  const [segment, setSegment] = useState<"results" | "saved">("results");
  const [filters, setFilters] = useState(noFilters);
  const [filtering, setFiltering] = useState(false);
  const [changingCity, setChangingCity] = useState(false);

  if (state.status === "loading") return <LoadingView />;

  const countryCode = user?.location?.countryCode ?? null;

  if (state.status === "pick" || changingCity) {
    return (
      <TabScreen title={t("tabs.search")}>
        {countryCode ? (
          <CityPicker
            countryCode={countryCode}
            busy={false}
            onChoose={(city) => {
              choose(city);
              setChangingCity(false);
            }}
          />
        ) : null}
        {state.status === "ready" ? (
          <SecondaryButton label={t("search.cancelCity")} onPress={() => setChangingCity(false)} />
        ) : null}
      </TabScreen>
    );
  }

  const tabs = (
    <Segmented
      options={[
        { value: "results", label: t("search.results") },
        { value: "saved", label: t("search.saved") },
      ]}
      selected={segment}
      onSelect={setSegment}
    />
  );

  return (
    <>
      {segment === "results" ? (
        <Results
          city={state.city}
          filters={filters}
          tabs={tabs}
          onChangeCity={() => setChangingCity(true)}
          onFilter={() => setFiltering(true)}
        />
      ) : (
        <SpecialistList
          source={searchApi.saved}
          header={tabs}
          countKey="search.savedCount"
          emptyTitle={t("search.savedEmptyTitle")}
          emptyMessage={t("search.savedEmptyMessage")}
        />
      )}
      {filtering ? (
        <FiltersSheet
          filters={filters}
          onApply={(next) => {
            setFilters(next);
            setFiltering(false);
          }}
          onClose={() => setFiltering(false)}
        />
      ) : null}
    </>
  );
}

type ResultsProps = {
  city: NamedPlace;
  filters: SearchFilters;
  tabs: ReactNode;
  onChangeCity: () => void;
  onFilter: () => void;
};

function Results({ city, filters, tabs, onChangeCity, onFilter }: ResultsProps) {
  const { t } = useTranslation();
  const source = useCallback((page: number) => searchApi.search(city.id, filters, page), [city.id, filters]);
  const active = [filters.tradeId, filters.maxPrice, filters.paymentMethod, filters.availableNow || null].filter(
    (value) => value !== null,
  ).length;

  return (
    <SpecialistList
      source={source}
      header={
        <>
          {tabs}
          <NavRow
            icon="pin"
            title={t("search.city")}
            value={translateLocationName(city.id, city.name)}
            onPress={onChangeCity}
          />
          <SecondaryButton
            label={active > 0 ? t("search.filtersCount", { count: active }) : t("search.filters")}
            onPress={onFilter}
          />
        </>
      }
      countKey="search.count"
      emptyTitle={t("search.emptyTitle")}
      emptyMessage={t("search.emptyMessage")}
    />
  );
}
