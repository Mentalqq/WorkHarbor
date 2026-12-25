import * as SecureStore from "expo-secure-store";
import type { NamedPlace } from "./locations-api";

const key = (userId: string) => `workharbor.searchCity.${userId}`;

export const cityStorage = {
  async load(userId: string): Promise<NamedPlace | null> {
    const stored = await SecureStore.getItemAsync(key(userId));
    if (!stored) return null;
    const city: unknown = JSON.parse(stored);
    return typeof city === "object" && city !== null && "id" in city && "name" in city
      ? { id: String(city.id), name: String(city.name) }
      : null;
  },
  async save(userId: string, city: NamedPlace): Promise<void> {
    await SecureStore.setItemAsync(key(userId), JSON.stringify(city));
  },
};
