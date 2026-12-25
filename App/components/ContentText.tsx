import { StyleSheet, Text, type TextProps } from "react-native";

// RN Web aligns a Text by its own content, so Latin text filling an RTL row sits on the left; hugging it keeps it at the start.
export function ContentText({ style, ...props }: TextProps) {
  return <Text {...props} style={[styles.hug, style]} />;
}

const styles = StyleSheet.create({
  hug: { alignSelf: "flex-start", maxWidth: "100%" },
});
