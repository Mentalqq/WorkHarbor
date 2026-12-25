import { getLocales } from "expo-localization";
import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from "react";
import {
  DEFAULT_LANGUAGE,
  isLanguage,
  isRtlLanguage,
  translate,
  type Language,
  type Translate,
} from "./i18n";
import { languageStorage } from "./language-storage";

type LanguageContextValue = {
  language: Language;
  isRtl: boolean;
  t: Translate;
  setLanguage: (language: Language) => void;
};

const LanguageContext = createContext<LanguageContextValue | null>(null);

function deviceLanguage(): Language {
  const code = getLocales()[0]?.languageCode;
  return isLanguage(code) ? code : DEFAULT_LANGUAGE;
}

export function LanguageProvider({ children }: { children: ReactNode }) {
  const [language, setLanguageState] = useState<Language | null>(null);

  useEffect(() => {
    let cancelled = false;
    languageStorage
      .load()
      .catch(() => null)
      .then((stored) => {
        if (!cancelled) setLanguageState(stored ?? deviceLanguage());
      });
    return () => {
      cancelled = true;
    };
  }, []);

  const setLanguage = useCallback((next: Language) => {
    setLanguageState(next);
    void languageStorage.save(next).catch(() => undefined);
  }, []);

  const active = language ?? DEFAULT_LANGUAGE;
  const value = useMemo<LanguageContextValue>(
    () => ({
      language: active,
      isRtl: isRtlLanguage(active),
      t: (key, params) => translate(active, key, params),
      setLanguage,
    }),
    [active, setLanguage],
  );

  if (language === null) return null;
  return <LanguageContext.Provider value={value}>{children}</LanguageContext.Provider>;
}

export function useTranslation(): LanguageContextValue {
  const value = useContext(LanguageContext);
  if (!value) throw new Error("useTranslation must be used inside LanguageProvider");
  return value;
}
