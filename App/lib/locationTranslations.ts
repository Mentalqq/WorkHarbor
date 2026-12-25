const translations: Record<string, string> = {};

export function translateLocationName(id: string, name: string): string {
  return translations[id] ?? name;
}
