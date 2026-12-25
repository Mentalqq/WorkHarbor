import { useRef, useState } from "react";
import { locationsApi } from "../lib/locations-api";
import type { AddressSearchResult } from "../lib/location-types";
import type { Language } from "../lib/i18n";

const MIN_SEARCH_LENGTH = 3;

export function useAddressSearch(language: Language) {
  const [query, setQuery] = useState("");
  const [searching, setSearching] = useState(false);
  const [tooShort, setTooShort] = useState(false);
  const [results, setResults] = useState<AddressSearchResult[]>([]);
  const [failed, setFailed] = useState(false);
  const [sheetOpen, setSheetOpen] = useState(false);
  const latestRequestRef = useRef(0);

  function changeQuery(text: string) {
    setQuery(text);
    setTooShort(false);
  }

  async function submit() {
    const text = query.trim();
    if (text.length < MIN_SEARCH_LENGTH) return setTooShort(true);

    const request = ++latestRequestRef.current;
    setSearching(true);
    setFailed(false);
    let found: AddressSearchResult[] = [];
    let didFail = false;
    try {
      found = await locationsApi.searchAddress(text, language, null);
    } catch {
      didFail = true;
    }
    if (request !== latestRequestRef.current) return;
    setResults(found);
    setFailed(didFail);
    setSearching(false);
    setSheetOpen(true);
  }

  return {
    query,
    changeQuery,
    submit,
    searching,
    tooShort,
    results,
    failed,
    sheetOpen,
    closeSheet: () => setSheetOpen(false),
  };
}
