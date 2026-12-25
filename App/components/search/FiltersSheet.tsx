import { useState } from "react";
import { StyleSheet, Text } from "react-native";
import { useResource } from "../../hooks/use-resource";
import { catalogName } from "../../lib/catalog-names";
import { useTranslation } from "../../lib/language";
import { parsePrice } from "../../lib/price";
import { noFilters, type SearchFilters } from "../../lib/search-api";
import { specialistApi } from "../../lib/specialist-api";
import { typography, useStyles, type Theme } from "../../lib/theme";
import { BottomSheet } from "../BottomSheet";
import { ChoiceRow } from "../ChoiceRow";
import { ErrorState } from "../ErrorState";
import { LoadingView } from "../LoadingView";
import { PrimaryButton } from "../PrimaryButton";
import { SecondaryButton } from "../SecondaryButton";
import { TextField } from "../TextField";
import { ToggleRow } from "../ToggleRow";

type Props = { filters: SearchFilters; onApply: (filters: SearchFilters) => void; onClose: () => void };

const sorts = ["recommended", "pricelow", "pricehigh"] as const;
const payments = ["cash", "directtransfer"] as const;

export function FiltersSheet({ filters, onApply, onClose }: Props) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const trades = useResource(specialistApi.getTrades);
  const [draft, setDraft] = useState(filters);
  const [price, setPrice] = useState(filters.maxPrice === null ? "" : String(filters.maxPrice));
  const maxPrice = price.trim() ? parsePrice(price) : null;
  const priceInvalid = price.trim() !== "" && maxPrice === null;

  const change = (next: Partial<SearchFilters>) => setDraft((current) => ({ ...current, ...next }));

  return (
    <BottomSheet title={t("search.filters")} onClose={onClose}>
      <Text style={styles.section}>{t("filters.trade")}</Text>
      {trades.state.status === "loading" ? <LoadingView /> : null}
      {trades.state.status === "error" ? <ErrorState error={trades.state.error} onRetry={trades.retry} /> : null}
      {trades.state.status === "ready" ? (
        <>
          <ChoiceRow label={t("filters.any")} checked={!draft.tradeId} onPress={() => change({ tradeId: null })} />
          {trades.state.data.map((trade) => (
            <ChoiceRow
              key={trade.id}
              label={catalogName(language, trade.key, trade.name)}
              checked={draft.tradeId === trade.id}
              onPress={() => change({ tradeId: trade.id })}
            />
          ))}
        </>
      ) : null}
      <TextField
        label={t("filters.maxPrice")}
        value={price}
        onChangeText={setPrice}
        keyboardType="decimal-pad"
        error={priceInvalid ? t("filters.maxPriceInvalid") : null}
      />
      <Text style={styles.section}>{t("filters.payment")}</Text>
      <ChoiceRow
        label={t("filters.any")}
        checked={!draft.paymentMethod}
        onPress={() => change({ paymentMethod: null })}
      />
      {payments.map((method) => (
        <ChoiceRow
          key={method}
          label={t(`setup.payments.${method}`)}
          checked={draft.paymentMethod === method}
          onPress={() => change({ paymentMethod: method })}
        />
      ))}
      <ToggleRow
        icon="clock"
        title={t("filters.availableNow")}
        subtitle={t("filters.availableNowHint")}
        value={draft.availableNow}
        onValueChange={(availableNow) => change({ availableNow })}
      />
      <Text style={styles.section}>{t("filters.sort")}</Text>
      {sorts.map((sort) => (
        <ChoiceRow key={sort} label={t(`filters.${sort}`)} checked={draft.sort === sort} onPress={() => change({ sort })} />
      ))}
      <PrimaryButton
        label={t("filters.apply")}
        onPress={() => onApply({ ...draft, maxPrice })}
        disabled={priceInvalid}
      />
      <SecondaryButton label={t("filters.clear")} onPress={() => onApply(noFilters)} />
    </BottomSheet>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    section: { ...typography.label, color: theme.color.muted },
  });
}
