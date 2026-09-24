import { StyleSheet, View } from "react-native";
import Svg, { Circle, Path } from "react-native-svg";
import { useStyles, useTheme, type Theme } from "../lib/theme";

const PIN_WIDTH = 34;
const PIN_HEIGHT = 42;
const RING_SIZE = 46;

// The pin tip sits exactly on the centre of the parent, which is where the map reports its centre.
export function MapCenterPin() {
  const theme = useTheme();
  const { styles } = useStyles(createStyles);

  return (
    <View pointerEvents="none" style={styles.overlay}>
      <View style={styles.anchor}>
        <View style={styles.ring} />
        <Svg width={PIN_WIDTH} height={PIN_HEIGHT} viewBox="0 0 24 30">
          <Path d="M12 30C12 30 2 19.5 2 11.5a10 10 0 0 1 20 0C22 19.5 12 30 12 30z" fill={theme.color.accent} />
          <Circle cx={12} cy={11.5} r={4.3} fill={theme.color.floating} />
        </Svg>
      </View>
    </View>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    overlay: { ...StyleSheet.absoluteFill, alignItems: "center", justifyContent: "center" },
    anchor: { height: PIN_HEIGHT * 2, alignItems: "center" },
    ring: {
      position: "absolute",
      top: PIN_HEIGHT - RING_SIZE / 2,
      width: RING_SIZE,
      height: RING_SIZE,
      borderRadius: RING_SIZE / 2,
      backgroundColor: theme.color.tintBorder,
      opacity: 0.6,
    },
  });
}
