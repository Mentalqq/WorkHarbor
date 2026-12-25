import { StyleSheet, Text } from "react-native";
import { typography, useStyles, type Theme } from "../lib/theme";
import { BottomSheet } from "./BottomSheet";
import { ErrorBanner } from "./ErrorBanner";
import { PrimaryButton } from "./PrimaryButton";
import { SecondaryButton } from "./SecondaryButton";

type Props = {
  title: string;
  message: string;
  keepLabel: string;
  confirmLabel: string;
  busy: boolean;
  error: string | null;
  onKeep: () => void;
  onConfirm: () => void;
};

// The safe choice is the primary button.
export function ConfirmSheet({ title, message, keepLabel, confirmLabel, busy, error, onKeep, onConfirm }: Props) {
  const { styles } = useStyles(createStyles);

  return (
    <BottomSheet title={title} onClose={onKeep}>
      <Text style={styles.message}>{message}</Text>
      <ErrorBanner message={error} />
      <PrimaryButton label={keepLabel} onPress={onKeep} />
      <SecondaryButton label={confirmLabel} onPress={onConfirm} loading={busy} />
    </BottomSheet>
  );
}

function createStyles(theme: Theme) {
  return StyleSheet.create({
    message: { ...typography.body, color: theme.color.muted },
  });
}
