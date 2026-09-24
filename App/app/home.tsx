import { Redirect } from "expo-router";
import { useMemo } from "react";
import { StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { PrimaryButton } from "../components/PrimaryButton";
import { useTranslation } from "../lib/language";
import { destinationFor, routes, useSession } from "../lib/session";
import { space, typography, useTheme, type Theme } from "../lib/theme";

export default function Home() {
  const { t } = useTranslation();
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.top, insets.bottom), [theme, insets.top, insets.bottom]);
  const { status, user, signOut } = useSession();

  if (status === "signedOut") return <Redirect href={routes.signIn} />;
  if (!user) return null;

  const destination = destinationFor(user);
  if (destination !== routes.home) return <Redirect href={destination} />;

  return (
    <View style={styles.container}>
      <View style={styles.greeting}>
        <Text style={styles.title}>{t("home.greeting", { name: user.fullName ?? user.email ?? "" })}</Text>
        <Text style={styles.subtitle}>
          {t("home.roleLine", { role: t(user.role === "specialist" ? "home.role.specialist" : "home.role.client") })}
        </Text>
      </View>
      <PrimaryButton label={t("home.signOut")} onPress={() => void signOut()} />
    </View>
  );
}

function createStyles(theme: Theme, insetTop: number, insetBottom: number) {
  return StyleSheet.create({
    container: {
      flex: 1,
      justifyContent: "space-between",
      paddingHorizontal: space[28],
      paddingTop: insetTop + space[40],
      paddingBottom: insetBottom + space[40],
      backgroundColor: theme.color.bg,
    },
    greeting: { gap: space[8] },
    title: { ...typography.display, color: theme.color.ink },
    subtitle: { ...typography.lead, color: theme.color.muted },
  });
}
