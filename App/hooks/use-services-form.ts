import { useState } from "react";
import { parsePrice } from "../lib/price";
import { serviceChanges, type PricedService } from "../lib/service-changes";
import { useSpecialist } from "../lib/specialist";
import { specialistApi, type SpecialistProfile, type Trade } from "../lib/specialist-api";

// Mirror SpecialistTradeEntity.MaxPerProfile and SpecialistServiceEntity.MaxPerProfile.
export const MAX_TRADES = 5;
export const MAX_SERVICES = 30;

export function useServicesForm(profile: SpecialistProfile, catalog: readonly Trade[]) {
  const { refresh } = useSpecialist();
  const [tradeIds, setTradeIds] = useState(() => profile.trades.filter((id) => catalog.some((t) => t.id === id)));
  const [prices, setPrices] = useState<Record<string, string>>(() =>
    Object.fromEntries(profile.services.map((service) => [service.catalogServiceId, String(service.price)])),
  );

  const chosen = catalog
    .filter((trade) => tradeIds.includes(trade.id))
    .flatMap((trade) => trade.services)
    .flatMap((service) => {
      const text = prices[service.id];
      return text === undefined ? [] : [{ catalogServiceId: service.id, price: parsePrice(text) }];
    });
  const priced = chosen.filter((service): service is PricedService => service.price !== null);
  const valid = chosen.length > 0 && chosen.length <= MAX_SERVICES && priced.length === chosen.length;

  function toggleTrade(tradeId: string) {
    setTradeIds((ids) => {
      if (ids.includes(tradeId)) return ids.filter((id) => id !== tradeId);
      return ids.length < MAX_TRADES ? [...ids, tradeId] : ids;
    });
  }

  function toggleService(serviceId: string) {
    setPrices((current) => {
      const { [serviceId]: removed, ...rest } = current;
      return removed === undefined ? { ...current, [serviceId]: "" } : rest;
    });
  }

  function setPrice(serviceId: string, text: string) {
    setPrices((current) => ({ ...current, [serviceId]: text }));
  }

  // Diffs against what the server holds now, so a retry after a half-finished save is safe.
  async function save() {
    const changes = serviceChanges(await specialistApi.getProfile(), tradeIds, priced);
    for (const serviceId of changes.remove) await specialistApi.removeService(serviceId);
    if (changes.tradeIds) await specialistApi.setTrades(changes.tradeIds);
    for (const { catalogServiceId, price } of changes.add) await specialistApi.addService(catalogServiceId, price);
    for (const { serviceId, price } of changes.reprice) await specialistApi.changeServicePrice(serviceId, price);
    await refresh();
  }

  return { tradeIds, prices, chosenCount: chosen.length, valid, toggleTrade, toggleService, setPrice, save };
}
