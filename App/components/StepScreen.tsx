import { useMemo, type ReactElement, type ReactNode } from "react";
import { KeyboardAvoidingView, ScrollView, StyleSheet, View, type RefreshControlProps } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { space, useTheme, type Theme } from "../lib/theme";
import { StepHeader } from "./StepHeader";

type Props = {
  step: { current: number; total: number } | null;
  onBack: () => void;
  children: ReactNode;
  footer: ReactNode;
  refreshControl?: ReactElement<RefreshControlProps>;
};

export function StepScreen({ step, onBack, children, footer, refreshControl }: Props) {
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.bottom), [theme, insets.bottom]);

  return (
    <KeyboardAvoidingView style={styles.root} behavior="padding">
      <StepHeader step={step} onBack={onBack} />

      <ScrollView
        keyboardShouldPersistTaps="handled"
        contentContainerStyle={styles.content}
        refreshControl={refreshControl}
      >
        {children}
        <View style={styles.spacer} />
        {footer}
      </ScrollView>
    </KeyboardAvoidingView>
  );
}

function createStyles(theme: Theme, insetBottom: number) {
  return StyleSheet.create({
    root: { flex: 1, backgroundColor: theme.color.bg },
    content: {
      flexGrow: 1,
      paddingHorizontal: space[28],
      paddingTop: space[24],
      paddingBottom: space[40] + insetBottom,
      gap: space[20],
    },
    spacer: { flex: 1 },
  });
}
