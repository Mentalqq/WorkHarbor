import { Platform, Switch, type SwitchProps } from "react-native";
import { useTheme } from "../lib/theme";

type Props = Pick<SwitchProps, "accessibilityLabel" | "value" | "onValueChange" | "disabled">;

export function AppSwitch(props: Props) {
  const { color } = useTheme();
  // react-native-web colours the "on" knob from its own prop and falls back to teal.
  const web = Platform.OS === "web" ? { activeThumbColor: color.knob } : {};

  return (
    <Switch
      {...props}
      {...web}
      trackColor={{ true: color.accent, false: color.tintBorder }}
      thumbColor={props.value ? color.knob : color.knobOff}
    />
  );
}
