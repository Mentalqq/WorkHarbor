import * as SecureStore from "expo-secure-store";
import { isLanguage, type Language } from "./i18n";

const LANGUAGE_KEY = "workharbor.language";

export const languageStorage = {
  async save(language: Language): Promise<void> {
    await SecureStore.setItemAsync(LANGUAGE_KEY, language);
  },
  async load(): Promise<Language | null> {
    const stored = await SecureStore.getItemAsync(LANGUAGE_KEY);
    return isLanguage(stored) ? stored : null;
  },
};
