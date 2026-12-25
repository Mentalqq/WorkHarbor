import { useState } from "react";
import { StyleSheet, Text } from "react-native";
import { useAction } from "../hooks/use-action";
import { accountApi } from "../lib/account-api";
import { errorMessage } from "../lib/errors";
import { useTranslation } from "../lib/language";
import { useSession } from "../lib/session";
import { useSpecialist } from "../lib/specialist";
import { typography, useStyles, type Theme } from "../lib/theme";
import { ErrorBanner } from "./ErrorBanner";
import { SecondaryButton } from "./SecondaryButton";
import { TextField } from "./TextField";

// Mirrors UserEntity.MaxFullNameLength.
const MAX_NAME_LENGTH = 100;

export function SettingsName() {
  const { t } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { user, updateUser } = useSession();
  const { state, refresh } = useSpecialist();
  const [name, setName] = useState(user?.fullName ?? "");
  const [saved, setSaved] = useState(false);
  const { busy, error, run } = useAction();
  const trimmed = name.trim();
  const changed = trimmed !== "" && trimmed !== user?.fullName;

  function save() {
    void run(async () => {
      updateUser(await accountApi.updateProfile(trimmed));
      setSaved(true);
      if (state.status === "ready") await refresh();
    });
  }

  return (
    <>
      <TextField
        label={t("settings.name")}
        value={name}
        onChangeText={(text) => {
          setName(text);
          setSaved(false);
        }}
        maxLength={MAX_NAME_LENGTH}
      />
      {changed ? <SecondaryButton label={t("common.save")} onPress={save} loading={busy} /> : null}
      {saved && !changed ? <Text style={styles.saved}>{t("settings.nameSaved")}</Text> : null}
      <ErrorBanner message={errorMessage(error, t)} />
    </>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    saved: { ...typography.footnote, color: theme.color.accentText },
  });
}
