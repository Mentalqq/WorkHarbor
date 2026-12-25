import { Pressable, ScrollView, StyleSheet, Text } from "react-native";
import { formatDayKey } from "../../lib/dates";
import { useTranslation } from "../../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";

type Props = {
  days: readonly { key: string; free: boolean }[];
  selected: string;
  onSelect: (key: string) => void;
};

export function DayStrip({ days, selected, onSelect }: Props) {
  const { language } = useTranslation();
  const { styles } = useStyles(createStyles);

  return (
    <ScrollView horizontal contentContainerStyle={styles.strip}>
      {days.map((day) => {
        const { weekday, date } = formatDayKey(day.key, language);
        const active = day.key === selected;
        return (
          <Pressable
            key={day.key}
            accessibilityRole="button"
            accessibilityLabel={`${weekday} ${date}`}
            accessibilityState={{ selected: active }}
            onPress={() => onSelect(day.key)}
            style={[styles.day, active && styles.daySelected]}
          >
            <Text style={[styles.weekday, !day.free && styles.full, active && styles.textSelected]}>{weekday}</Text>
            <Text style={[styles.date, !day.free && styles.full, active && styles.textSelected]}>{date}</Text>
          </Pressable>
        );
      })}
    </ScrollView>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    strip: { gap: space[8] },
    day: {
      minWidth: size.dayCell,
      alignItems: "center",
      paddingVertical: space[10],
      paddingHorizontal: space[8],
      gap: space[4],
      borderRadius: radius.control,
      backgroundColor: color.surface,
    },
    daySelected: { backgroundColor: color.accentFill },
    weekday: { ...typography.footnote, color: color.muted },
    date: { ...typography.bodyBold, color: color.ink },
    full: { color: color.placeholder },
    textSelected: { color: color.onAccent },
  });
}
