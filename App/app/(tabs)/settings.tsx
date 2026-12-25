import { router } from "expo-router";
import { useState } from "react";
import { StyleSheet, Text } from "react-native";
import { ConfirmSheet } from "../../components/ConfirmSheet";
import { ErrorBanner } from "../../components/ErrorBanner";
import { LanguageSheet } from "../../components/LanguageSheet";
import { NavRow } from "../../components/NavRow";
import { RoleCards } from "../../components/RoleCards";
import { SecondaryButton } from "../../components/SecondaryButton";
import { SettingsName } from "../../components/SettingsName";
import { SettingsSpecialist } from "../../components/SettingsSpecialist";
import { TabScreen } from "../../components/TabScreen";
import { useAction } from "../../hooks/use-action";
import { accountApi } from "../../lib/account-api";
import type { Role } from "../../lib/account-types";
import { errorMessage } from "../../lib/errors";
import { languages } from "../../lib/i18n";
import { useTranslation } from "../../lib/language";
import { hideThenBecomeClient, isListedInSearch } from "../../lib/role-switch";
import { useSession } from "../../lib/session";
import { typography, useStyles, type Theme } from "../../lib/theme";

export default function SettingsTab() {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { user, updateUser, signOut } = useSession();
  const [choosingLanguage, setChoosingLanguage] = useState(false);
  const role = useAction();
  const leaving = useAction();
  const [confirmingHide, setConfirmingHide] = useState(false);

  if (!user) return null;

  function changeRole(next: Role) {
    if (next === user?.role) return;
    void role.run(async () => {
      if (next === "client" && (await isListedInSearch())) setConfirmingHide(true);
      else updateUser(await accountApi.updateRole(next));
    });
  }

  function hideAndSwitch() {
    void role.run(async () => {
      updateUser(await hideThenBecomeClient());
      setConfirmingHide(false);
    });
  }

  return (
    <TabScreen title={t("tabs.settings")}>
      <SettingsName />

      <Text style={styles.section}>{t("settings.role")}</Text>
      <RoleCards value={user.role} onChange={changeRole} />
      {confirmingHide ? null : <ErrorBanner message={errorMessage(role.error, t)} />}

      <NavRow
        icon="globe"
        title={t("settings.language")}
        value={languages.find((option) => option.code === language)?.nativeName}
        onPress={() => setChoosingLanguage(true)}
      />
      <NavRow icon="bell" title={t("settings.notifications")} onPress={() => router.push("/notifications")} />

      {user.role === "specialist" ? (
        <>
          <Text style={styles.section}>{t("settings.profile")}</Text>
          <SettingsSpecialist />
        </>
      ) : null}

      <SecondaryButton label={t("settings.signOut")} onPress={() => void leaving.run(signOut)} loading={leaving.busy} />
      <LanguageSheet visible={choosingLanguage} onClose={() => setChoosingLanguage(false)} />
      {confirmingHide ? (
        <ConfirmSheet
          title={t("role.hide.title")}
          message={t("role.hide.message")}
          keepLabel={t("role.hide.keep")}
          confirmLabel={t("role.hide.confirm")}
          busy={role.busy}
          error={errorMessage(role.error, t)}
          onKeep={() => setConfirmingHide(false)}
          onConfirm={hideAndSwitch}
        />
      ) : null}
    </TabScreen>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    section: { ...typography.label, color: theme.color.muted },
  });
}
