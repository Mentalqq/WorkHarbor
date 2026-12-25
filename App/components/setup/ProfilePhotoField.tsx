import { Image, StyleSheet, Text, View } from "react-native";
import { useTranslation } from "../../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";
import { Icon } from "../Icon";
import { RemotePhoto } from "../RemotePhoto";
import { SecondaryButton } from "../SecondaryButton";

type Props = { fileId: string | null; externalUrl: string | null; busy: boolean; onPick: () => void };

export function ProfilePhotoField({ fileId, externalUrl, busy, onPick }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const label = t("setup.about.photo");

  return (
    <View style={styles.field}>
      <Text style={styles.label}>{label}</Text>
      {fileId || externalUrl ? null : <Text style={styles.required}>{t("setup.about.photoRequired")}</Text>}
      <View style={styles.row}>
        {fileId ? (
          <RemotePhoto key={fileId} fileId={fileId} label={label} style={styles.avatar} />
        ) : externalUrl ? (
          <Image accessibilityLabel={label} source={{ uri: externalUrl }} style={styles.avatar} />
        ) : (
          <View style={[styles.avatar, styles.placeholder]}>
            <Icon name="user" size={size.emptyIcon} color={theme.color.placeholder} />
          </View>
        )}
        <SecondaryButton
          label={t(fileId || externalUrl ? "setup.about.changePhoto" : "setup.about.addPhoto")}
          onPress={onPick}
          loading={busy}
        />
      </View>
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    field: { gap: space[8] },
    label: { ...typography.label, color: color.muted },
    required: { ...typography.footnote, color: color.accentText },
    row: { flexDirection: "row", alignItems: "center", gap: space[14] },
    avatar: { width: size.avatar, height: size.avatar, borderRadius: radius.pill, backgroundColor: color.surface },
    placeholder: { alignItems: "center", justifyContent: "center" },
  });
}
