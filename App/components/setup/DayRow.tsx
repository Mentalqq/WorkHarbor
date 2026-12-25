import { Pressable, StyleSheet, Switch, Text, View } from "react-native";
import { formatTime, type DayHours, type HoursProblem } from "../../lib/hours";
import { useTranslation } from "../../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";

type Props = {
  day: DayHours;
  problem: HoursProblem | undefined;
  onToggle: (enabled: boolean) => void;
  onEdit: () => void;
};

export function DayRow({ day, problem, onToggle, onEdit }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const name = t(`day.${day.day}`);
  // Isolated so the range keeps start-to-end order inside right-to-left text.
  const range = `\u2066${formatTime(day.start)} - ${formatTime(day.end)}${day.night ? " +1" : ""}\u2069`;

  return (
    <View style={styles.container}>
      <View style={styles.row}>
        <Switch
          accessibilityLabel={name}
          value={day.enabled}
          onValueChange={onToggle}
          trackColor={{ true: theme.color.accent, false: theme.color.tintBorder }}
          thumbColor={theme.color.knob}
        />
        <View style={styles.name}>
          <Text style={styles.title}>{name}</Text>
        </View>
        {day.enabled ? (
          <Pressable
            accessibilityRole="button"
            accessibilityLabel={t("setup.hours.edit", { day: name })}
            hitSlop={space[10]}
            onPress={onEdit}
          >
            <Text style={styles.range}>{range}</Text>
          </Pressable>
        ) : (
          <Text style={styles.off}>{t("setup.hours.off")}</Text>
        )}
      </View>
      {problem ? <Text style={styles.error}>{t(`setup.hours.${problem}`)}</Text> : null}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    container: {
      gap: space[6],
      paddingVertical: space[8],
      paddingHorizontal: space[14],
      borderRadius: radius.card,
      backgroundColor: color.surface,
    },
    row: { minHeight: size.pill, flexDirection: "row", alignItems: "center", gap: space[10] },
    name: { flex: 1, minWidth: 0 },
    title: { ...typography.cardTitle, color: color.ink },
    range: { ...typography.bodyBold, color: color.accentText },
    off: { ...typography.body, color: color.placeholder },
    error: { ...typography.footnote, color: color.error },
  });
}
