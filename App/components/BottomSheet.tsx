import { useMemo, type ReactNode } from "react";
import { KeyboardAvoidingView, Modal, Pressable, ScrollView, StyleSheet, Text, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";
import { radius, space, typography, useTheme, type Theme } from "../lib/theme";
import { DirectionView } from "./DirectionView";

type Props = { title: string; onClose: () => void; children: ReactNode };

// Mounted only while open, so its content starts frech each time.
export function BottomSheet({ title, onClose, children }: Props) {
  const theme = useTheme();
  const insets = useSafeAreaInsets();
  const styles = useMemo(() => createStyles(theme, insets.bottom), [theme, insets.bottom]);

  return (
    <Modal visible transparent animationType="slide" statusBarTranslucent onRequestClose={onClose}>
      <DirectionView>
        <KeyboardAvoidingView style={styles.backdrop} behavior="padding">
          <Pressable style={styles.dismiss} onPress={onClose} accessibilityLabel={title} />
          <View style={styles.sheet}>
            <ScrollView keyboardShouldPersistTaps="handled" contentContainerStyle={styles.content}>
              <Text accessibilityRole="header" style={styles.title}>
                {title}
              </Text>
              {children}
            </ScrollView>
          </View>
        </KeyboardAvoidingView>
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
      maxHeight: "85%",
      backgroundColor: color.bg,
      borderTopLeftRadius: radius.bottomSheet,
      borderTopRightRadius: radius.bottomSheet,
    },
    content: { padding: space[20], paddingBottom: insetBottom + space[24], gap: space[12] },
    title: { ...typography.title, color: color.ink },
  });
}
