import { StyleSheet, Text, View } from "react-native";
import { useTranslation } from "../../lib/language";
import { space, typography, useStyles, type Theme } from "../../lib/theme";
import { TimeColumn } from "./TimeColumn";

const HOURS = Array.from({ length: 24 }, (_, hour) => hour);
const MINUTE_STEPS = Array.from({ length: 12 }, (_, index) => index * 5);

type Props = { label: string; value: number; onChange: (minutes: number) => void };

export function TimeList({ label, value, onChange }: Props) {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);
  const hour = Math.floor(value / 60);
  const minute = value % 60;
  // A time saved elsewhere may fall between the steps and must stay visible.
  const minutes = MINUTE_STEPS.includes(minute) ? MINUTE_STEPS : [...MINUTE_STEPS, minute].sort((a, b) => a - b);

  return (
    <View style={styles.container}>
      <Text style={styles.label}>{label}</Text>
      <View style={styles.columns}>
        <TimeColumn
          options={HOURS}
          selected={hour}
          optionLabel={(option) => t("setup.hours.hour", { label, value: option })}
          onSelect={(next) => onChange(next * 60 + minute)}
        />
        <TimeColumn
          options={minutes}
          selected={minute}
          optionLabel={(option) => t("setup.hours.minute", { label, value: option })}
          onSelect={(next) => onChange(hour * 60 + next)}
        />
      </View>
    </View>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    container: { flex: 1, minWidth: 0, gap: space[6] },
    label: { ...typography.label, color: theme.color.muted, textAlign: "center" },
    // Clock digits read hour then minute in every language.
    columns: { flexDirection: "row", gap: space[4], direction: "ltr" },
  });
}
