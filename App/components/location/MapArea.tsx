import type { ReactNode } from "react";
import { ActivityIndicator, Pressable, StyleSheet, Text, View } from "react-native";
import { mapStyleUrl } from "../../lib/config";
import { useTranslation } from "../../lib/language";
import type { MapFlyTarget, MapView } from "../../lib/map-types";
import { radius, space, typography, useStyles, type Theme } from "../../lib/theme";
import { MapCenterPin } from "../MapCenterPin";
import MapDom from "../MapDom";

type Props = {
  initialView: MapView | null;
  loadFailed: boolean;
  onRetry: () => void;
  flyTo: MapFlyTarget | null;
  onMoveEnd: (latitude: number, longitude: number, byUser: boolean) => Promise<void>;
  pinned: boolean;
  children: ReactNode;
};

const mapDomStyles = StyleSheet.create({ map: { flex: 1 } });
const mapDomProps = { style: mapDomStyles.map } as const;

export function MapArea({ initialView, loadFailed, onRetry, flyTo, onMoveEnd, pinned, children }: Props) {
  const { t, language } = useTranslation();
  const { theme, styles } = useStyles(createStyles);

  return (
    <View style={styles.area}>
      {initialView ? (
        <MapDom
          dom={mapDomProps}
          initialView={initialView}
          flyTo={flyTo}
          language={language}
          styleUrl={mapStyleUrl}
          onMoveEnd={onMoveEnd}
        />
      ) : (
        <View style={styles.placeholder}>
          {loadFailed ? (
            <>
              <Text style={styles.problemText}>{t("location.mapLoadError")}</Text>
              <Pressable accessibilityRole="button" onPress={onRetry} style={styles.retry}>
                <Text style={styles.retryLabel}>{t("common.retry")}</Text>
              </Pressable>
            </>
          ) : (
            <ActivityIndicator color={theme.color.accent} />
          )}
        </View>
      )}

      {pinned ? <MapCenterPin /> : null}

      {children}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    area: { flex: 1, backgroundColor: color.surface },
    placeholder: { flex: 1, alignItems: "center", justifyContent: "center", gap: space[12], padding: space[24] },
    problemText: { ...typography.input, color: color.error },
    retry: {
      paddingVertical: space[10],
      paddingHorizontal: space[16],
      borderRadius: radius.control,
      backgroundColor: color.tint,
    },
    retryLabel: { ...typography.bodyBold, color: color.tintText },
  });
}
