import { Pressable } from "react-native";
import { useTranslation } from "../../lib/language";
import { space, useTheme } from "../../lib/theme";
import { Icon } from "../Icon";

type Props = { name: string; saved: boolean; onToggle: (saved: boolean) => void };

export function SaveButton({ name, saved, onToggle }: Props) {
  const { t } = useTranslation();
  const theme = useTheme();

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={t(saved ? "specialist.unsave" : "specialist.save", { name })}
      accessibilityState={{ selected: saved }}
      hitSlop={space[12]}
      onPress={() => onToggle(!saved)}
    >
      <Icon name="heart" size={22} color={saved ? theme.color.accentText : theme.color.muted} filled={saved} />
    </Pressable>
  );
}
