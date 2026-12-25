import { useRef, useState } from "react";
import { pinKeyOf, type Pin } from "../lib/location-draft";
import type { MapFlyTarget } from "../lib/map-types";

export function useMapPin() {
  const [pin, setPin] = useState<Pin | null>(null);
  const [flyTo, setFlyTo] = useState<MapFlyTarget | null>(null);
  const pinPlacedRef = useRef(false);
  const flyNonceRef = useRef(0);

  function setPinIfMoved(next: Pin) {
    setPin((previous) => (previous && pinKeyOf(previous) === pinKeyOf(next) ? previous : next));
  }

  function placePin(latitude: number, longitude: number, zoom: number) {
    pinPlacedRef.current = true;
    setPinIfMoved({ latitude, longitude });
    flyNonceRef.current += 1;
    setFlyTo({ latitude, longitude, zoom, nonce: flyNonceRef.current });
  }

  // The map also reports its own initial settling; that must not place a pin.
  async function handleMoveEnd(latitude: number, longitude: number, byUser: boolean) {
    if (!byUser && !pinPlacedRef.current) return;
    pinPlacedRef.current = true;
    setPinIfMoved({ latitude, longitude });
  }

  return { pin, flyTo, placePin, handleMoveEnd };
}
