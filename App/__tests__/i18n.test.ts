import { ar } from "../lib/i18n/ar";
import { en } from "../lib/i18n/en";

const placeholdersOf = (text: string) => (text.match(/\{\w+\}/g) ?? []).sort();

describe.each([["ar", ar]])("%s dictionary", (_language, table) => {
  it("has the same keys as English", () => {
    expect(Object.keys(table).sort()).toEqual(Object.keys(en).sort());
  });

  it("keeps every placeholder", () => {
    const translated: Record<string, string> = table;
    for (const [key, text] of Object.entries(en)) {
      expect([key, placeholdersOf(translated[key] ?? "")]).toEqual([key, placeholdersOf(text)]);
    }
  });

  it("has no blank strings", () => {
    expect(Object.entries({ ...en, ...table }).filter(([, text]) => text.trim() === "")).toEqual([]);
  });
});
