export class ConfigError extends Error {}

// Metro inlines EXPO_PUBLIC_* only for literal `process.env.NAME` accesses, so each is read here by name.
export const apiUrl = process.env.EXPO_PUBLIC_API_URL;
export const authMode = process.env.EXPO_PUBLIC_AUTH_MODE;
export const mapStyleUrl = process.env.EXPO_PUBLIC_MAP_STYLE_URL ?? "https://tiles.openfreemap.org/styles/liberty";
