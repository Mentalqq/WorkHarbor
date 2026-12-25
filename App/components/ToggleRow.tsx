import { StyleSheet, Switch, Text, View } from "react-native";
import { radius, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon, type IconName } from "./Icon";

type Props = {
  icon: IconName;
  title: string;
  subtitle: string;
  value: boolean;
  onValueChange: (value: boolean) => void;
  disabled?: boolean;
};

export function ToggleRow({ icon, title, subtitle, value, onValueChange, disabled = false }: Props) {
  const { theme, styles } = useStyles(createStyles);

  return (
    <View style={styles.row}>
      <Icon name={icon} size={18} color={theme.color.tintText} />
      <View style={styles.texts}>
        <Text style={styles.title}>{title}</Text>
        <Text style={styles.subtitle}>{subtitle}</Text>
      </View>
      <Switch
        accessibilityLabel={title}
        value={value}
        onValueChange={onValueChange}
        disabled={disabled}
        trackColor={{ true: theme.color.accent, false: theme.color.tintBorder }}
        thumbColor={theme.color.knob}
      />
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    row: {
      flexDirection: "row",
      alignItems: "center",
      gap: space[10],
      paddingVertical: space[14],
      paddingHorizontal: space[16],
      borderRadius: radius.card,
      backgroundColor: color.tint,
    },
    texts: { flex: 1, minWidth: 0, gap: 2 },
    title: { ...typography.toggleTitle, color: color.tintText },
    subtitle: { ...typography.footnote, color: color.tintMuted },
  });
}
