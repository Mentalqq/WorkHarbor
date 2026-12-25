import { useState } from "react";
import { getDevicePosition } from "../lib/geo";

export type LocateNotice = "denied" | "unavailable" | null;

export function useLocate(onFound: (latitude: number, longitude: number) => void) {
  const [locating, setLocating] = useState(false);
  const [notice, setNotice] = useState<LocateNotice>(null);

  async function locate() {
    setLocating(true);
    setNotice(null);
    const result = await getDevicePosition();
    setLocating(false);
    if (result.status === "ok") onFound(result.latitude, result.longitude);
    else setNotice(result.status);
  }

  return { locating, notice, locate };
}
