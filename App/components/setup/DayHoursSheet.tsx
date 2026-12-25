import { useMemo } from "react";
import { Modal, Pressable, StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import type { DayHours } from "../../lib/hours";
import { useTranslation } from "../../lib/language";
import { radius, space, typography, useTheme, type Theme } from "../../lib/theme";
import { DirectionView } from "../DirectionView";
import { PrimaryButton } from "../PrimaryButton";
import { SecondaryButton } from "../SecondaryButton";
import { ToggleRow } from "../ToggleRow";
import { TimeList } from "./TimeList";

type Props = {
  day: DayHours | null;
  onChange: (day: DayHours) => void;
  onApplyWeekdays: (day: DayHours) => void;
  onClose: () => void;
};

export function DayHoursSheet({ day, onChange, onApplyWeekdays, onClose }: Props) {
  const { t } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.bottom), [theme, insets.bottom]);

  return (
    <Modal visible={day !== null} transparent animationType="slide" statusBarTranslucent onRequestClose={onClose}>
      <DirectionView>
        {day ? (
          <View style={styles.backdrop}>
            <Pressable style={styles.dismiss} onPress={onClose} accessibilityLabel={t("common.done")} />
            <View style={styles.sheet}>
              <Text accessibilityRole="header" style={styles.title}>
                {t(`day.${day.day}`)}
              </Text>
              <View style={styles.times}>
                <TimeList
                  label={t("setup.hours.start")}
                  value={day.start}
                  onChange={(start) => onChange({ ...day, start })}
                />
                <TimeList label={t("setup.hours.end")} value={day.end} onChange={(end) => onChange({ ...day, end })} />
              </View>
              <ToggleRow
                icon="clock"
                title={t("setup.hours.night")}
                subtitle={t("setup.hours.nightHint")}
                value={day.night}
                onValueChange={(night) => onChange({ ...day, night })}
              />
              <SecondaryButton label={t("setup.hours.applyWeekdays")} onPress={() => onApplyWeekdays(day)} />
              <PrimaryButton label={t("common.done")} onPress={onClose} />
            </View>
          </View>
        ) : null}
      </DirectionView>
    </Modal>
  );
}

function createStyles(theme: Theme, insetBottom: number) {
  const { color } = theme;
  return StyleSheet.create({
    backdrop: { flex: 1, backgroundColor: color.scrim, justifyContent: "flex-end" },
    dismiss: { flex: 1 },
    sheet: {
      backgroundColor: color.bg,
      borderTopLeftRadius: radius.bottomSheet,
      borderTopRightRadius: radius.bottomSheet,
      paddingTop: space[20],
      paddingHorizontal: space[20],
      paddingBottom: insetBottom + space[24],
      gap: space[14],
    },
    title: { ...typography.title, color: color.ink },
    times: { flexDirection: "row", gap: space[14] },
  });
}
