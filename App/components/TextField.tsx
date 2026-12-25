import { useState } from "react";
import { StyleSheet, Text, TextInput, View, type TextInputProps } from "react-native";
import { useTranslation } from "../lib/language";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";

type Props = Pick<
  TextInputProps,
  "value" | "onChangeText" | "placeholder" | "keyboardType" | "autoCapitalize" | "autoComplete" | "maxLength" | "multiline"
> & {
  label: string;
  error?: string | null;
  tall?: boolean;
};

export function TextField({ label, value, error, tall = false, ...inputProps }: Props) {
  const { theme, styles } = useStyles(createStyles);
  const [focused, setFocused] = useState(false);
  const { isRtl } = useTranslation();
  const filled = Boolean(value);

  return (
    <View style={styles.field}>
      <Text style={styles.label}>{label}</Text>
      <TextInput
        {...inputProps}
        value={value}
        accessibilityLabel={label}
        placeholderTextColor={theme.color.placeholder}
        onFocus={() => setFocused(true)}
        onBlur={() => setFocused(false)}
        style={[
          styles.input,
          tall && styles.inputTall,
          filled && styles.inputFilled,
          focused && styles.inputFocused,
          inputProps.multiline ? styles.inputMultiline : isRtl && styles.inputRtl,
          Boolean(error) && styles.inputError,
        ]}
      />
      {error ? <Text style={styles.error}>{error}</Text> : null}
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    field: { gap: space[6] },
    label: { ...typography.label, color: color.muted },
    input: {
      ...typography.inputCompact,
      height: size.control,
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: "transparent",
      backgroundColor: color.surface,
      paddingHorizontal: space[16],
      color: color.ink,
    },
    inputTall: { ...typography.input, height: size.controlTall },
    inputFilled: { ...typography.input, backgroundColor: color.tint, color: color.tintText },
    inputFocused: { borderColor: color.accent },
    inputRtl: { textAlign: "right" },
    inputError: { borderColor: color.error },
    inputMultiline: { height: size.textArea, paddingVertical: space[12], textAlignVertical: "top" },
    error: { ...typography.footnote, color: color.error },
  });
}
