import { Pressable, StyleSheet, Text, View } from "react-native";
import { useTranslation } from "../../lib/language";
import type { ProfilePhoto } from "../../lib/specialist-api";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";
import { Icon } from "../Icon";
import { RemotePhoto } from "../RemotePhoto";
import { SecondaryButton } from "../SecondaryButton";

// Mirrors SpecialistPhotoEntity.MaxWorkPhotos.
const MAX_WORK_PHOTOS = 5;

type Props = {
  photos: readonly ProfilePhoto[];
  busy: boolean;
  onAdd: () => void;
  onRemove: (fileId: string) => void;
};

export function WorkPhotos({ photos, busy, onAdd, onRemove }: Props) {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const ordered = [...photos].sort((a, b) => a.position - b.position);

  return (
    <View style={styles.field}>
      <Text style={styles.label}>{t("setup.about.workPhotos", { max: MAX_WORK_PHOTOS })}</Text>
      <View style={styles.grid}>
        {ordered.map((photo, index) => (
          <View key={photo.fileId}>
            <RemotePhoto
              fileId={photo.fileId}
              label={t("setup.about.workPhoto", { number: index + 1 })}
              style={styles.photo}
            />
            <Pressable
              accessibilityRole="button"
              accessibilityLabel={t("setup.about.removeWorkPhoto", { number: index + 1 })}
              disabled={busy}
              hitSlop={space[8]}
              onPress={() => onRemove(photo.fileId)}
              style={styles.remove}
            >
              <Icon name="close" size={14} color={theme.color.ink} strokeWidth={2.5} />
            </Pressable>
          </View>
        ))}
      </View>
      {photos.length < MAX_WORK_PHOTOS ? (
        <SecondaryButton label={t("setup.about.addWorkPhoto")} onPress={onAdd} loading={busy} />
      ) : null}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    field: { gap: space[8] },
    label: { ...typography.label, color: color.muted },
    grid: { flexDirection: "row", flexWrap: "wrap", gap: space[10] },
    photo: { width: size.photo, height: size.photo, borderRadius: radius.control, backgroundColor: color.surface },
    remove: {
      position: "absolute",
      top: space[4],
      end: space[4],
      width: size.photoRemove,
      height: size.photoRemove,
      borderRadius: radius.pill,
      alignItems: "center",
      justifyContent: "center",
      backgroundColor: color.floating,
    },
  });
}
