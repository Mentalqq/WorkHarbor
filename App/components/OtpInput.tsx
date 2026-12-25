import { useState } from "react";
import { StyleSheet, Text, TextInput, View } from "react-native";
import { asciiDigits } from "../lib/digits";
import { radius, size, space, typography, useStyles, type Theme } from "../lib/theme";

type Props = {
  value: string;
  onChange: (value: string) => void;
  length: number;
  editable: boolean;
  hasError: boolean;
  accessibilityLabel: string;
};

export function OtpInput({ value, onChange, length, editable, hasError, accessibilityLabel }: Props) {
  const { styles } = useStyles(createStyles);
  const [focused, setFocused] = useState(false);
  const activeIndex = Math.min(value.length, length - 1);

  return (
    <View style={styles.row}>
      {Array.from({ length }, (_, index) => (
        <View
          key={index}
          style={[
            styles.box,
            focused && editable && index === activeIndex && styles.boxActive,
            hasError && styles.boxError,
          ]}
        >
          <Text style={styles.digit}>{value[index] ?? ""}</Text>
        </View>
      ))}
      {/* Hidden overlay input: one real field keeps paste and SMS autofill working across all boxes. */}
      <TextInput
        value={value}
        onChangeText={(text) => onChange(asciiDigits(text).slice(0, length))}
        editable={editable}
        autoFocus
        caretHidden
        keyboardType="number-pad"
        maxLength={length}
        textContentType="oneTimeCode"
        autoComplete="sms-otp"
        accessibilityLabel={accessibilityLabel}
        onFocus={() => setFocused(true)}
        onBlur={() => setFocused(false)}
        style={styles.hiddenInput}
      />
    </View>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    // Digits fill left-to-right in every language (see PhoneField).
    row: { flexDirection: "row", gap: space[8], direction: "ltr" },
    box: {
      flex: 1,
      height: size.otpBox,
      borderRadius: radius.control,
      borderWidth: 1.5,
      borderColor: "transparent",
      backgroundColor: color.tint,
      alignItems: "center",
      justifyContent: "center",
    },
    boxActive: { borderColor: color.accent },
    boxError: { borderColor: color.error },
    digit: { ...typography.otp, color: color.tintText },
    hiddenInput: { ...StyleSheet.absoluteFill, opacity: 0 },
  });
}
