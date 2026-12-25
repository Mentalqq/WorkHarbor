import { Pressable, StyleSheet, Text, View } from "react-native";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";

type Props<T extends string> = {
  options: readonly { value: T; label: string }[];
  selected: T;
  onSelect: (value: T) => void;
};

export function Segmented<T extends string>({ options, selected, onSelect }: Props<T>) {
  const { styles } = useStyles(createStyles);

  return (
    <View style={styles.track} accessibilityRole="tablist">
      {options.map((option) => (
        <Pressable
          key={option.value}
          accessibilityRole="tab"
          accessibilityState={{ selected: option.value === selected }}
          onPress={() => onSelect(option.value)}
          style={[styles.segment, option.value === selected && styles.segmentSelected]}
        >
          <Text numberOfLines={1} style={[styles.label, option.value === selected && styles.labelSelected]}>
            {option.label}
          </Text>
        </Pressable>
      ))}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    track: {
      flexDirection: "row",
      gap: space[4],
      padding: space[4],
      borderRadius: radius.control,
      backgroundColor: color.surface,
    },
    segment: {
      flex: 1,
      minWidth: 0,
      minHeight: size.pill,
      alignItems: "center",
      justifyContent: "center",
      borderRadius: radius.control,
    },
    segmentSelected: { backgroundColor: color.accentFill },
    label: { ...typography.label, color: color.muted },
    labelSelected: { color: color.onAccent },
  });
}
