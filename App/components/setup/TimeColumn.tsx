import { useRef } from "react";
import { Pressable, ScrollView, StyleSheet, Text } from "react-native";
import { radius, size, typography, useStyles, type Theme } from "../../lib/theme";

type Props = {
  options: readonly number[];
  selected: number;
  optionLabel: (value: string) => string;
  onSelect: (value: number) => void;
};

const ROWS_ABOVE_SELECTED = 2;
const pad = (value: number) => String(value).padStart(2, "0");

export function TimeColumn({ options, selected, optionLabel, onSelect }: Props) {
  const { styles } = useStyles(createStyles);
  const list = useRef<ScrollView>(null);
  const scrolled = useRef(false);

  // Once, on open: later taps must not move the list under the finger.
  function revealSelected() {
    if (scrolled.current) return;
    scrolled.current = true;
    const row = Math.max(0, options.indexOf(selected) - ROWS_ABOVE_SELECTED);
    list.current?.scrollTo({ y: row * size.timeOption, animated: false });
  }

  return (
    <ScrollView ref={list} style={styles.column} onContentSizeChange={revealSelected} nestedScrollEnabled>
      {options.map((option) => (
        <Pressable
          key={option}
          accessibilityRole="button"
          accessibilityLabel={optionLabel(pad(option))}
          accessibilityState={{ selected: option === selected }}
          onPress={() => onSelect(option)}
          style={[styles.option, option === selected && styles.optionSelected]}
        >
          <Text style={[styles.text, option === selected && styles.textSelected]}>{pad(option)}</Text>
        </Pressable>
      ))}
    </ScrollView>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    column: { flex: 1, minWidth: 0, height: size.timeList, borderRadius: radius.control, backgroundColor: color.surface },
    option: { height: size.timeOption, alignItems: "center", justifyContent: "center", borderRadius: radius.control },
    optionSelected: { backgroundColor: color.accentFill },
    text: { ...typography.input, color: color.ink },
    textSelected: { color: color.onAccent },
  });
}
