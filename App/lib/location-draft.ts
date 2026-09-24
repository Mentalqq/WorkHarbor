export type LocationDraft = {
  countryCode: string;
  countryId: string;
  countryName: string;
  cityId: string | null;
  cityName: string;
  regionName: string | null;
  isCityMatched: boolean;
  address: string;
  postalCode: string | null;
  latitude: number;
  longitude: number;
};

function isDraft(value: unknown): value is LocationDraft {
  if (typeof value !== "object" || value === null) return false;
  const draft = value as Record<string, unknown>;
  return (
    typeof draft.countryCode === "string" &&
    typeof draft.countryId === "string" &&
    typeof draft.countryName === "string" &&
    typeof draft.cityName === "string" &&
    typeof draft.isCityMatched === "boolean" &&
    typeof draft.address === "string" &&
    typeof draft.latitude === "number" &&
    typeof draft.longitude === "number"
  );
}

export function encodeDraft(draft: LocationDraft): string {
  return JSON.stringify(draft);
}

export function decodeDraft(raw: string | string[] | undefined): LocationDraft | null {
  if (typeof raw !== "string") return null;
  try {
    const parsed: unknown = JSON.parse(raw);
    return isDraft(parsed) ? parsed : null;
  } catch {
    return null;
  }
}
