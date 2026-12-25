import { Pressable, StyleSheet, Text, View } from "react-native";
import { formatClock } from "../../lib/dates";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";

type Props = {
  slots: readonly string[];
  timeZone: string;
  selected: string | null;
  onSelect: (startsAt: string) => void;
};

export function TimeGrid({ slots, timeZone, selected, onSelect }: Props) {
  const { styles } = useStyles(createStyles);

  return (
    <View style={styles.grid}>
      {slots.map((slot) => {
        const active = slot === selected;
        const label = formatClock(slot, timeZone);
        return (
          <Pressable
            key={slot}
            accessibilityRole="button"
            accessibilityLabel={label}
            accessibilityState={{ selected: active }}
            onPress={() => onSelect(slot)}
            style={[styles.slot, active && styles.slotSelected]}
          >
            <Text style={[styles.text, active && styles.textSelected]}>{label}</Text>
          </Pressable>
        );
      })}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    grid: { flexDirection: "row", flexWrap: "wrap", gap: space[8] },
    slot: {
      minWidth: size.dayCell,
      minHeight: size.pill,
      alignItems: "center",
      justifyContent: "center",
      paddingHorizontal: space[10],
      borderRadius: radius.control,
      backgroundColor: color.surface,
    },
    slotSelected: { backgroundColor: color.accentFill },
    text: { ...typography.input, color: color.ink },
    textSelected: { color: color.onAccent },
  });
}
