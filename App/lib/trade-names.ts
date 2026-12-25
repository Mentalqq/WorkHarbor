import { catalogName } from "./catalog-names";
import type { Language } from "./i18n";
import type { Trade } from "./specialist-api";

export function tradeNames(trades: readonly Trade[], ids: readonly string[], language: Language): string {
  return trades
    .filter((trade) => ids.includes(trade.id))
    .map((trade) => catalogName(language, trade.key, trade.name))
    .join(" · ");
}
