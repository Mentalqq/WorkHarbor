import { cityStorage } from "../lib/city-storage";
import { languageStorage } from "../lib/language-storage";
import { tokenStorage } from "../lib/token-storage";
import { secureStore } from "../test-support/secure-store";

it("keeps both tokens or reports none", async () => {
  await tokenStorage.save({ accessToken: "a", refreshToken: "r" });
  await expect(tokenStorage.load()).resolves.toEqual({ accessToken: "a", refreshToken: "r" });

  secureStore.delete("workharbor.refreshToken");
  await expect(tokenStorage.load()).resolves.toBeNull();

  await tokenStorage.clear();
  expect(secureStore.size).toBe(0);
});

it("remembers the city per user and ignores a value of the wrong shape", async () => {
  await cityStorage.save("u1", { id: "c1", name: "Cairo" });
  await expect(cityStorage.load("u1")).resolves.toEqual({ id: "c1", name: "Cairo" });
  await expect(cityStorage.load("u2")).resolves.toBeNull();

  secureStore.set("workharbor.searchCity.u1", '{"id":"c1"}');
  await expect(cityStorage.load("u1")).resolves.toBeNull();
});

it("returns only a supported language", async () => {
  await languageStorage.save("ar");
  await expect(languageStorage.load()).resolves.toBe("ar");

  secureStore.set("workharbor.language", "xx");
  await expect(languageStorage.load()).resolves.toBeNull();
});
