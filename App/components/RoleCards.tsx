import { Pressable, StyleSheet, Text, View } from "react-native";
import type { Role } from "../lib/api";
import type { StringKey } from "../lib/i18n";
import { useTranslation } from "../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";
import { Icon, type IconName } from "./Icon";

type Props = {
  value: Role | null;
  onChange: (role: Role) => void;
};

const cards: readonly { role: Role; icon: IconName; title: StringKey; subtitle: StringKey }[] = [
  { role: "client", icon: "home", title: "role.client.title", subtitle: "role.client.subtitle" },
  { role: "specialist", icon: "briefcase", title: "role.specialist.title", subtitle: "role.specialist.subtitle" },
];

export function RoleCards({ value, onChange }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);

  return (
    <View style={styles.list} accessibilityRole="radiogroup">
      {cards.map((card) => {
        const selected = card.role === value;
        return (
          <Pressable
            key={card.role}
            accessibilityRole="radio"
            accessibilityState={{ checked: selected }}
            onPress={() => onChange(card.role)}
            style={[styles.card, selected && styles.cardSelected]}
          >
            <View style={[styles.tile, selected && styles.tileSelected]}>
              <Icon name={card.icon} size={22} color={selected ? theme.color.onAccent : theme.color.ink} />
            </View>
            <View style={styles.texts}>
              <Text style={[styles.title, selected && styles.titleSelected]}>{t(card.title)}</Text>
              <Text style={[styles.subtitle, selected && styles.subtitleSelected]}>{t(card.subtitle)}</Text>
            </View>
            {selected ? (
              <View style={styles.badge}>
                <Icon name="check" size={13} color={theme.color.accentText} strokeWidth={2.5} />
              </View>
            ) : null}
          </Pressable>
        );
      })}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    list: { gap: space[12] },
    card: {
      flexDirection: "row",
      alignItems: "center",
      gap: space[14],
      padding: space[18],
      borderRadius: radius.card,
      backgroundColor: color.surface,
    },
    // The light accent is too pale for white text (3.7:1).
    cardSelected: { backgroundColor: color.selectedBg },
    tile: {
      width: size.iconTile,
      height: size.iconTile,
      borderRadius: radius.control,
      alignItems: "center",
      justifyContent: "center",
      backgroundColor: color.cardIconBg,
    },
    tileSelected: { backgroundColor: color.selectedIconBg },
    texts: { flex: 1, minWidth: 0, gap: 3 },
    title: { ...typography.cardTitle, color: color.ink },
    titleSelected: { color: color.onAccent },
    subtitle: { ...typography.cardSubtitle, color: color.muted },
    subtitleSelected: { color: color.onAccent },
    badge: {
      position: "absolute",
      top: space[14],
      end: space[14],
      width: 22,
      height: 22,
      borderRadius: radius.pill,
      backgroundColor: color.badgeBg,
      alignItems: "center",
      justifyContent: "center",
    },
  });
}
