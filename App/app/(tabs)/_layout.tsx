import { Redirect } from "expo-router";
import { Tabs } from "expo-router/js-tabs";
import type { ColorValue } from "react-native";
import { StyleSheet } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { Icon, type IconName } from "../../components/Icon";
import { useUnreadCount } from "../../hooks/use-unread-count";
import { useTranslation } from "../../lib/language";
import { destinationFor, homeFor, routes, useSession } from "../../lib/session";
import { size, typography, useStyles, type Theme } from "../../lib/theme";

function tabIcon(name: IconName) {
  function TabIcon({ color, size }: { color: ColorValue; size: number }) {
    return <Icon name={name} color={String(color)} size={size} />;
  }
  return TabIcon;
}

export default function TabsLayout() {
  const { t } = useTranslation();
  const { theme, styles } = useStyles(createStyles);
  const { status, user } = useSession();
  const unread = useUnreadCount();
  const insets = useSafeAreaInsets();

  if (status === "signedOut") return <Redirect href={routes.signIn} />;
  if (!user) return null;
  if (destinationFor(user) !== homeFor(user)) return <Redirect href={destinationFor(user)} />;

  return (
    <Tabs
      screenListeners={{ focus: () => void unread.refresh() }}
      screenOptions={{
        headerShown: false,
        sceneStyle: styles.scene,
        tabBarStyle: [styles.bar, { height: size.tabBar + insets.bottom }],
        tabBarLabelStyle: styles.label,
        tabBarActiveTintColor: theme.color.accentText,
        tabBarInactiveTintColor: theme.color.muted,
      }}
    >
      <Tabs.Screen
        name="search"
        options={{
          title: t("tabs.search"),
          tabBarIcon: tabIcon("search"),
          ...(user.role === "specialist" ? { href: null } : {}),
        }}
      />
      <Tabs.Screen name="bookings" options={{ title: t("tabs.bookings"), tabBarIcon: tabIcon("calendar") }} />
      <Tabs.Screen
        name="messages"
        options={{
          title: t("tabs.messages"),
          tabBarIcon: tabIcon("chat"),
          tabBarBadge: unread.count > 0 ? unread.count : undefined,
        }}
      />
      <Tabs.Screen name="settings" options={{ title: t("tabs.settings"), tabBarIcon: tabIcon("settings") }} />
    </Tabs>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    scene: { backgroundColor: color.bg },
    bar: { backgroundColor: color.surface, borderTopColor: color.border },
    label: typography.tabLabel,
  });
}
