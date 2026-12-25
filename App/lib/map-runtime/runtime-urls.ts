import { rtlPluginSource } from "./rtl-plugin-source.generated";
import { workerSource } from "./worker-source.generated";

function blobUrl(source: string): string {
  return URL.createObjectURL(new Blob([source], { type: "text/javascript" }));
}

let cachedWorkerUrl: string | null = null;
let cachedRtlPluginUrl: string | null = null;

// Never revoked: MapLibre spawns workers and fetches the plugin from these URLs long after they are handed over.
export function getWorkerUrl(): string {
  cachedWorkerUrl ??= blobUrl(workerSource);
  return cachedWorkerUrl;
}

export function getRtlPluginUrl(): string {
  cachedRtlPluginUrl ??= blobUrl(rtlPluginSource);
  return cachedRtlPluginUrl;
}
