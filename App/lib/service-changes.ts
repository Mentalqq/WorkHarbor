import type { ProfileService } from "./specialist-api";

export type PricedService = { catalogServiceId: string; price: number };

export type ServiceChanges = {
  remove: string[];
  tradeIds: string[] | null;
  add: PricedService[];
  reprice: { serviceId: string; price: number }[];
};

// Apply in this order: a trade cannot be removed while it has services, nor a service added before its trade.
export function serviceChanges(
  current: { trades: readonly string[]; services: readonly ProfileService[] },
  tradeIds: readonly string[],
  chosen: readonly PricedService[],
): ServiceChanges {
  const existing = new Map(current.services.map((service) => [service.catalogServiceId, service]));
  const wanted = new Set(chosen.map((service) => service.catalogServiceId));
  const sameTrades =
    tradeIds.length === current.trades.length && tradeIds.every((id) => current.trades.includes(id));

  return {
    remove: current.services.filter((service) => !wanted.has(service.catalogServiceId)).map((service) => service.id),
    tradeIds: sameTrades ? null : [...tradeIds],
    add: chosen.filter((service) => !existing.has(service.catalogServiceId)),
    reprice: chosen.flatMap(({ catalogServiceId, price }) => {
      const service = existing.get(catalogServiceId);
      return service && service.price !== price ? [{ serviceId: service.id, price }] : [];
    }),
  };
}
