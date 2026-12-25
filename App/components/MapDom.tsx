"use dom";

import {
  AttributionControl,
  type ExpressionSpecification,
  getRTLTextPluginStatus,
  Map as MapLibreMap,
  setRTLTextPlugin,
  setWorkerUrl,
} from "maplibre-gl";
import "maplibre-gl/dist/maplibre-gl.css";
import type { DOMProps } from "expo/dom";
import { useEffect, useRef } from "react";
import { getRtlPluginUrl, getWorkerUrl } from "../lib/map-runtime/runtime-urls";
import type { MapFlyTarget, MapView } from "../lib/map-types";

type Props = {
  initialView: MapView;
  flyTo: MapFlyTarget | null;
  language: string;
  styleUrl: string;
  onMoveEnd: (latitude: number, longitude: number, byUser: boolean) => Promise<void>;
  dom?: DOMProps;
};

const FALLBACK_ZOOM = 15;

// maplibre-gl 6 cannot derive its worker URL from a Metro bundle (no http import.meta.url), so the inlined Blob worker is set explicitly.
setWorkerUrl(getWorkerUrl());

function labelExpression(language: string): ExpressionSpecification {
  if (language === "en") return ["coalesce", ["get", "name_en"], ["get", "name"]];
  return ["coalesce", ["get", `name:${language}`], ["get", "name_en"], ["get", "name"]];
}

function applyLabelLanguage(map: MapLibreMap, language: string) {
  const expression = labelExpression(language);
  for (const layer of map.getStyle().layers) {
    if (layer.type !== "symbol") continue;
    const textField: unknown = map.getLayoutProperty(layer.id, "text-field");
    // Road shields and house numbers use other fields; only layers that show a place name are rewritten.
    if (textField && JSON.stringify(textField).includes('"name')) {
      map.setLayoutProperty(layer.id, "text-field", expression);
    }
  }
}

function registerRtlPlugin() {
  if (getRTLTextPluginStatus() !== "unavailable") return;
  setRTLTextPlugin(getRtlPluginUrl(), true).catch((error: unknown) => {
    console.warn("Arabic text plugin failed to load; map labels will not be shaped.", error);
  });
}

export default function MapDom({ initialView, flyTo, language, styleUrl, onMoveEnd }: Props) {
  const containerRef = useRef<HTMLDivElement>(null);
  const mapRef = useRef<MapLibreMap | null>(null);
  const languageRef = useRef(language);
  const onMoveEndRef = useRef(onMoveEnd);
  const initialViewRef = useRef(initialView);
  const styleUrlRef = useRef(styleUrl);
  const lastFlyNonceRef = useRef<number | null>(null);

  // Declared first so the effects below read the current values.
  useEffect(() => {
    languageRef.current = language;
    onMoveEndRef.current = onMoveEnd;
  });

  useEffect(() => {
    const container = containerRef.current;
    if (!container) return undefined;

    if (languageRef.current === "ar") registerRtlPlugin();

    const start = initialViewRef.current;
    const map = new MapLibreMap({
      container,
      style: styleUrlRef.current,
      center: [start.longitude, start.latitude],
      zoom: start.zoom,
      attributionControl: false,
    });
    map.addControl(new AttributionControl({ compact: true }), "bottom-left");
    map.on("style.load", () => applyLabelLanguage(map, languageRef.current));

    let movedByUser = false;
    map.on("movestart", (event) => {
      movedByUser = Boolean(event.originalEvent);
    });
    map.on("moveend", () => {
      const centre = map.getCenter();
      void onMoveEndRef.current(centre.lat, centre.lng, movedByUser);
      movedByUser = false;
    });

    mapRef.current = map;
    return () => {
      map.remove();
      mapRef.current = null;
    };
  }, []);

  useEffect(() => {
    if (language === "ar") registerRtlPlugin();
    const map = mapRef.current;
    if (map?.isStyleLoaded()) applyLabelLanguage(map, language);
  }, [language]);

  useEffect(() => {
    const map = mapRef.current;
    if (!map || !flyTo || lastFlyNonceRef.current === flyTo.nonce) return;
    lastFlyNonceRef.current = flyTo.nonce;
    map.flyTo({
      center: [flyTo.longitude, flyTo.latitude],
      zoom: flyTo.zoom ?? Math.max(map.getZoom(), FALLBACK_ZOOM),
      essential: true,
    });
  }, [flyTo]);

  return <div ref={containerRef} style={{ position: "absolute", top: 0, right: 0, bottom: 0, left: 0 }} />;
}
