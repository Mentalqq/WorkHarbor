import { ActivityIndicator, Pressable, StyleSheet } from "react-native";
import { useTranslation } from "../../lib/language";
import { radius, size, space, useStyles, type Theme } from "../../lib/theme";
import { Icon } from "../Icon";
import { floatingShadow } from "./floating-shadow";

type Props = {
  locating: boolean;
  onPress: () => void;
};

export function LocateButton({ locating, onPress }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={t("location.useCurrent")}
      disabled={locating}
      onPress={onPress}
      style={styles.button}
    >
      {locating ? (
        <ActivityIndicator color={theme.color.tintIcon} />
      ) : (
        <Icon name="pin" size={18} color={theme.color.tintIcon} strokeWidth={2} />
      )}
    </Pressable>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    button: {
      position: "absolute",
      end: space[16],
      bottom: space[16],
      width: size.iconTile,
      height: size.iconTile,
      alignItems: "center",
      justifyContent: "center",
      borderRadius: radius.control,
      backgroundColor: color.floating,
      boxShadow: floatingShadow(color.shadow),
    },
  });
}
