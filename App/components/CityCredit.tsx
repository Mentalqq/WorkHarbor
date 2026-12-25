import { Linking, StyleSheet, Text, type StyleProp, type TextStyle } from "react-native";
import { useTranslation } from "../lib/language";
import { useStyles, type Theme } from "../lib/theme";

const links: Record<string, { name: string; url: string }> = {
  "{source}": { name: "GeoNames", url: "https://www.geonames.org" },
  "{license}": { name: "CC BY 4.0", url: "https://creativecommons.org/licenses/by/4.0/" },
};

export function CityCredit({ style }: { style: StyleProp<TextStyle> }) {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);

  return (
    <Text style={style}>
      {t("location.cityCredit")
        .split(/(\{source\}|\{license\})/)
        .map((part) => {
          const link = links[part];
          if (!link) return part;
          return (
            <Text
              key={part}
              style={styles.link}
              accessibilityRole="link"
              onPress={() => void Linking.openURL(link.url).catch(() => undefined)}
            >
              {link.name}
            </Text>
          );
        })}
    </Text>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    link: { color: theme.color.accentText },
  });
}
