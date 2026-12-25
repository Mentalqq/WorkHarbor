import { Image, StyleSheet, Text, View } from "react-native";
import { radius, size, typography, useStyles, type Theme } from "../lib/theme";
import { RemotePhoto } from "./RemotePhoto";

type Props = { name: string; photoFileId: string | null; externalPhotoUrl: string | null; large?: boolean };

export function Avatar({ name, photoFileId, externalPhotoUrl, large = false }: Props) {
  const { styles } = useStyles(createStyles);
  const style = [styles.image, large && styles.large];

  if (photoFileId) return <RemotePhoto key={photoFileId} fileId={photoFileId} label={name} style={style} />;
  if (externalPhotoUrl) return <Image accessibilityLabel={name} source={{ uri: externalPhotoUrl }} style={style} />;
  return (
    <View style={[styles.image, styles.initialBox, large && styles.large]}>
      <Text style={styles.initial}>{Array.from(name.trim())[0]?.toUpperCase() ?? ""}</Text>
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    image: { width: size.iconTile, height: size.iconTile, borderRadius: radius.pill, backgroundColor: color.tint },
    large: { width: size.avatar, height: size.avatar },
    initialBox: { alignItems: "center", justifyContent: "center" },
    initial: { ...typography.title, color: color.tintText },
  });
}
