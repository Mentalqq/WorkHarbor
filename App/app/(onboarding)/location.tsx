import { router } from "expo-router";
import { useEffect, useMemo, useRef, useState } from "react";
import { ActivityIndicator, Pressable, StyleSheet, Text, TextInput, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { AddressSearchSheet } from "../../components/AddressSearchSheet";
import { Icon } from "../../components/Icon";
import MapDom from "../../components/MapDom";
import { MapCenterPin } from "../../components/MapCenterPin";
import { PrimaryButton } from "../../components/PrimaryButton";
import { StepHeader } from "../../components/StepHeader";
import {
  api,
  ApiError,
  type AddressSearchResult,
  type CountryResponse,
  type ReverseGeocodeResponse,
} from "../../lib/api";
import { mapStyleUrl } from "../../lib/config";
import { getDevicePosition, pickStartCountry } from "../../lib/geo";
import { useTranslation } from "../../lib/language";
import { encodeDraft, type LocationDraft } from "../../lib/location-draft";
import type { MapFlyTarget } from "../../lib/map-types";
import { registrationStep, routes, useSession } from "../../lib/session";
import { radius, size, space, typography, useTheme, type Theme } from "../../lib/theme";

const REVERSE_DEBOUNCE_MS = 500;
const MIN_SEARCH_LENGTH = 3;
const LOCATE_ZOOM = 17;
const SEARCH_RESULT_ZOOM = 17;

type Pin = { latitude: number; longitude: number };
type CountriesState = { status: "loading" } | { status: "error" } | { status: "ready"; countries: CountryResponse[] };
type Outcome = { kind: "ok"; data: ReverseGeocodeResponse } | { kind: "notFound" } | { kind: "failed" };
type LocateNotice = "denied" | "unavailable" | null;

const mapDomStyles = StyleSheet.create({ map: { flex: 1 } });
const mapDomProps = { style: mapDomStyles.map } as const;

function pinKeyOf(pin: Pin): string {
  return `${pin.latitude.toFixed(5)},${pin.longitude.toFixed(5)}`;
}

function buildDraft(data: ReverseGeocodeResponse, countries: readonly CountryResponse[], pin: Pin): LocationDraft | null {
  const country = countries.find((candidate) => candidate.isoCode.toUpperCase() === data.countryCode.toUpperCase());
  if (!data.isSupportedCountry || !country || !data.address || !data.cityName) return null;
  return {
    countryCode: country.isoCode,
    countryId: country.id,
    countryName: country.name,
    cityId: data.cityId,
    cityName: data.cityName,
    regionName: data.regionName,
    isCityMatched: data.isCityMatched,
    address: data.address,
    postalCode: data.postalCode,
    latitude: pin.latitude,
    longitude: pin.longitude,
  };
}

function addressLine(draft: LocationDraft): string {
  return [draft.address, draft.cityName, draft.regionName].filter(Boolean).join(", ");
}

export default function LocationStep() {
  const { t, language } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.bottom), [theme, insets.bottom]);
  const { user } = useSession();

  const [countriesState, setCountriesState] = useState<CountriesState>({ status: "loading" });
  const [reloadCount, setReloadCount] = useState(0);
  const [pin, setPin] = useState<Pin | null>(null);
  const [resolution, setResolution] = useState<{ key: string; outcome: Outcome } | null>(null);
  const [flyTo, setFlyTo] = useState<MapFlyTarget | null>(null);
  const [locating, setLocating] = useState(false);
  const [locateNotice, setLocateNotice] = useState<LocateNotice>(null);
  const [query, setQuery] = useState("");
  const [searching, setSearching] = useState(false);
  const [queryTooShort, setQueryTooShort] = useState(false);
  const [searchResults, setSearchResults] = useState<AddressSearchResult[]>([]);
  const [searchFailed, setSearchFailed] = useState(false);
  const [sheetOpen, setSheetOpen] = useState(false);
  const pinPlacedRef = useRef(false);
  const flyNonceRef = useRef(0);

  useEffect(() => {
    let cancelled = false;
    setCountriesState({ status: "loading" });
    api
      .getCountries()
      .then((countries) => {
        if (!cancelled) setCountriesState(countries.length > 0 ? { status: "ready", countries } : { status: "error" });
      })
      .catch(() => {
        if (!cancelled) setCountriesState({ status: "error" });
      });
    return () => {
      cancelled = true;
    };
  }, [reloadCount]);

  const countries = countriesState.status === "ready" ? countriesState.countries : null;
  const startCountry = useMemo(
    () => (countries ? pickStartCountry(countries, user?.phone ?? null) : null),
    [countries, user?.phone],
  );
  const initialView = useMemo(
    () =>
      startCountry
        ? { latitude: startCountry.latitude, longitude: startCountry.longitude, zoom: startCountry.defaultZoom }
        : null,
    [startCountry],
  );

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

  if (!user) return null;

  const outcome: Outcome | "loading" | null = !pin
    ? null
    : resolution?.key === resolutionKey
      ? resolution.outcome
      : "loading";
  const draft = outcome && outcome !== "loading" && outcome.kind === "ok" && pin && countries
    ? buildDraft(outcome.data, countries, pin)
    : null;

  function setPinIfMoved(next: Pin) {
    setPin((previous) => (previous && pinKeyOf(previous) === pinKeyOf(next) ? previous : next));
  }

  function flyToPlace(latitude: number, longitude: number, zoom: number) {
    flyNonceRef.current += 1;
    setFlyTo({ latitude, longitude, zoom, nonce: flyNonceRef.current });
  }

  function placePin(latitude: number, longitude: number, zoom: number) {
    pinPlacedRef.current = true;
    setPinIfMoved({ latitude, longitude });
    flyToPlace(latitude, longitude, zoom);
  }

  async function handleMoveEnd(latitude: number, longitude: number, byUser: boolean) {
    if (!byUser && !pinPlacedRef.current) return;
    pinPlacedRef.current = true;
    setPinIfMoved({ latitude, longitude });
  }

  async function locate() {
    setLocating(true);
    setLocateNotice(null);
    const result = await getDevicePosition();
    setLocating(false);
    if (result.status === "ok") placePin(result.latitude, result.longitude, LOCATE_ZOOM);
    else setLocateNotice(result.status);
  }

  async function submitSearch() {
    const text = query.trim();
    if (text.length < MIN_SEARCH_LENGTH) return setQueryTooShort(true);

    setSearching(true);
    setSearchFailed(false);
    try {
      setSearchResults(await api.searchAddress(text, language, null));
    } catch {
      setSearchResults([]);
      setSearchFailed(true);
    }
    setSearching(false);
    setSheetOpen(true);
  }

  function chooseResult(result: AddressSearchResult) {
    setSheetOpen(false);
    placePin(result.latitude, result.longitude, SEARCH_RESULT_ZOOM);
  }

  function changeQuery(text: string) {
    setQuery(text);
    setQueryTooShort(false);
  }

  function cardMessage(): { text: string; tone: "hint" | "line" | "problem" } {
    if (!outcome) return { text: t("location.hint"), tone: "hint" };
    if (outcome === "loading") return { text: t("location.finding"), tone: "hint" };
    if (outcome.kind === "failed") return { text: t("location.lookupError"), tone: "problem" };
    if (outcome.kind === "notFound") return { text: t("location.noAddress"), tone: "problem" };
    if (!outcome.data.isSupportedCountry) return { text: t("location.unsupported"), tone: "problem" };
    if (!draft) return { text: t("location.noAddress"), tone: "problem" };
    return { text: addressLine(draft), tone: "line" };
  }

  const message = cardMessage();
  const messageStyle = message.tone === "line" ? styles.lineText : message.tone === "problem" ? styles.problemText : styles.hintText;

  return (
    <View style={styles.root}>
      <StepHeader
        step={registrationStep(user.provider, "location")}
        onBack={() => (router.canGoBack() ? router.back() : router.replace(routes.role))}
      />

      <View style={styles.mapArea}>
        {initialView ? (
          <MapDom
            dom={mapDomProps}
            initialView={initialView}
            flyTo={flyTo}
            language={language}
            styleUrl={mapStyleUrl}
            onMoveEnd={handleMoveEnd}
          />
        ) : (
          <View style={styles.mapPlaceholder}>
            {countriesState.status === "error" ? (
              <>
                <Text style={styles.problemText}>{t("location.mapLoadError")}</Text>
                <Pressable
                  accessibilityRole="button"
                  onPress={() => setReloadCount((count) => count + 1)}
                  style={styles.retry}
                >
                  <Text style={styles.retryLabel}>{t("common.retry")}</Text>
                </Pressable>
              </>
            ) : (
              <ActivityIndicator color={theme.color.accent} />
            )}
          </View>
        )}

        {pin ? <MapCenterPin /> : null}

        <View style={styles.searchWrap}>
          <View style={styles.searchBar}>
            <Icon name="search" size={15} color={theme.color.placeholder} strokeWidth={2} />
            <TextInput
              value={query}
              onChangeText={changeQuery}
              onSubmitEditing={() => void submitSearch()}
              returnKeyType="search"
              placeholder={t("location.searchPlaceholder")}
              placeholderTextColor={theme.color.placeholder}
              accessibilityLabel={t("location.searchPlaceholder")}
              style={styles.searchInput}
            />
            {searching ? <ActivityIndicator color={theme.color.accent} /> : null}
          </View>
          {queryTooShort ? <Text style={styles.searchHint}>{t("location.searchTooShort")}</Text> : null}
        </View>

        <Pressable
          accessibilityRole="button"
          accessibilityLabel={t("location.useCurrent")}
          disabled={locating}
          onPress={() => void locate()}
          style={styles.locate}
        >
          {locating ? (
            <ActivityIndicator color={theme.color.tintIcon} />
          ) : (
            <Icon name="pin" size={18} color={theme.color.tintIcon} strokeWidth={2} />
          )}
        </Pressable>
      </View>

      <View style={styles.card}>
        <View style={styles.cardLine}>
          <Icon name="clock" size={17} color={theme.color.tintIcon} strokeWidth={2} />
          <Text numberOfLines={1} style={[styles.cardText, messageStyle]}>
            {message.text}
          </Text>
        </View>
        {locateNotice ? (
          <Text style={styles.notice}>{t(locateNotice === "denied" ? "location.denied" : "location.unavailable")}</Text>
        ) : null}
        <PrimaryButton
          label={t("common.continue")}
          disabled={!draft}
          onPress={() => {
            if (draft) router.push({ pathname: routes.locationConfirm, params: { draft: encodeDraft(draft) } });
          }}
        />
      </View>

      <AddressSearchSheet
        visible={sheetOpen}
        results={searchResults}
        failed={searchFailed}
        onSelect={chooseResult}
        onClose={() => setSheetOpen(false)}
      />
    </View>
  );
}

function createStyles(theme: Theme, insetBottom: number) {
  const { color } = theme;
  const floatingShadow = [{ offsetX: 0, offsetY: 3, blurRadius: 10, color: color.shadow }];
  return StyleSheet.create({
    root: { flex: 1, backgroundColor: color.bg },
    mapArea: { flex: 1, backgroundColor: color.surface },
    mapPlaceholder: { flex: 1, alignItems: "center", justifyContent: "center", gap: space[12], padding: space[24] },
    retry: {
      paddingVertical: space[10],
      paddingHorizontal: space[16],
      borderRadius: radius.control,
      backgroundColor: color.tint,
    },
    retryLabel: { ...typography.bodyBold, color: color.tintText },
    searchWrap: { position: "absolute", top: space[12], start: space[16], end: space[16], gap: space[6] },
    searchBar: {
      height: 44,
      flexDirection: "row",
      alignItems: "center",
      gap: space[8],
      paddingHorizontal: space[14],
      borderRadius: radius.control,
      backgroundColor: color.floating,
      boxShadow: floatingShadow,
    },
    searchInput: { ...typography.body, flex: 1, minWidth: 0, color: color.ink, padding: 0 },
    searchHint: {
      ...typography.footnote,
      alignSelf: "flex-start",
      paddingVertical: space[4],
      paddingHorizontal: space[10],
      borderRadius: radius.control,
      backgroundColor: color.floating,
      color: color.error,
    },
    locate: {
      position: "absolute",
      end: space[16],
      bottom: space[16],
      width: size.iconTile,
      height: size.iconTile,
      alignItems: "center",
      justifyContent: "center",
      borderRadius: radius.control,
      backgroundColor: color.floating,
      boxShadow: floatingShadow,
    },
    card: {
      backgroundColor: color.floating,
      borderTopStartRadius: radius.bottomSheet,
      borderTopEndRadius: radius.bottomSheet,
      paddingTop: space[18],
      paddingHorizontal: space[20],
      paddingBottom: space[24] + insetBottom,
      gap: space[14],
      boxShadow: [{ offsetX: 0, offsetY: -8, blurRadius: 24, color: color.shadow }],
    },
    cardLine: { flexDirection: "row", alignItems: "center", gap: space[10] },
    cardText: { flex: 1, minWidth: 0 },
    hintText: { ...typography.input, color: color.placeholder },
    lineText: { ...typography.input, color: color.ink },
    problemText: { ...typography.input, color: color.error },
    notice: { ...typography.footnote, color: color.muted },
  });
}
