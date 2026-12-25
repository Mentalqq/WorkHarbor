import { router } from "expo-router";
import { useMemo } from "react";
import { Pressable, StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { useTranslation } from "../../lib/language";
import { leaveScreen } from "../../lib/leave-screen";
import { useSession } from "../../lib/session";
import { size, space, typography, useTheme, type Theme } from "../../lib/theme";
import { ContentText } from "../ContentText";
import { Icon } from "../Icon";

export function ChatHeader({ bookingId, title }: { bookingId: string; title: string }) {
  const { t } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.top), [theme, insets.top]);
  const { user } = useSession();

  return (
    <View style={styles.header}>
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={t("common.back")}
        hitSlop={space[12]}
        onPress={() => leaveScreen(user)}
      >
        <Icon name="back" size={18} color={theme.color.ink} strokeWidth={2.25} />
      </Pressable>
      <View style={styles.titleBox}>
        <ContentText numberOfLines={1} accessibilityRole="header" style={styles.title}>
          {title}
        </ContentText>
      </View>
      <Pressable accessibilityRole="link" hitSlop={space[12]} onPress={() => router.push(`/booking/${bookingId}`)}>
        <Text style={styles.link}>{t("chat.viewBooking")}</Text>
      </Pressable>
    </View>
  );
}

function createStyles(theme: Theme, insetTop: number) {
  const { color } = theme;
  return StyleSheet.create({
    header: {
      height: size.header + insetTop,
      paddingTop: insetTop,
      flexDirection: "row",
      alignItems: "center",
      gap: space[12],
      paddingHorizontal: space[20],
      backgroundColor: color.surface,
      borderBottomWidth: 1,
      borderBottomColor: color.border,
    },
    titleBox: { flex: 1, minWidth: 0 },
    title: { ...typography.cardTitle, color: color.ink },
    link: { ...typography.bodyBold, color: color.accentText },
  });
}
