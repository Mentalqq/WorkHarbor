import { StyleSheet, Text } from "react-native";
import { brand } from "../lib/brand";
import { useStyles, type Theme } from "../lib/theme";

export function BrandName() {
  const { styles } = useStyles(createStyles);
  return (
    <>
      <Text style={styles.first}>{brand.name.slice(0, brand.nameSplitAt)}</Text>
      <Text style={styles.second}>{brand.name.slice(brand.nameSplitAt)}</Text>
    </>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    first: { color: theme.color.accentText },
    second: { color: theme.color.brand },
  });
}
