import {
  Manrope_400Regular,
  Manrope_500Medium,
  Manrope_600SemiBold,
  Manrope_700Bold,
  Manrope_800ExtraBold,
  useFonts,
} from "@expo-google-fonts/manrope";
import { StatusBar } from "expo-status-bar";
import { SafeAreaProvider } from "react-native-safe-area-context";
import { AppStack } from "../components/AppStack";
import { DirectionView } from "../components/DirectionView";
import { LanguageSync } from "../components/LanguageSync";
import { SessionGate } from "../components/SessionGate";
import { LanguageProvider } from "../lib/language";
import { SessionProvider } from "../lib/session";
import { SpecialistProvider } from "../lib/specialist";

export default function RootLayout() {
  const [fontsLoaded, fontError] = useFonts({
    Manrope_400Regular,
    Manrope_500Medium,
    Manrope_600SemiBold,
    Manrope_700Bold,
    Manrope_800ExtraBold,
  });

  if (!fontsLoaded && !fontError) return null;

  return (
    <SafeAreaProvider>
      <LanguageProvider>
        <SessionProvider>
          <SpecialistProvider>
            <DirectionView>
              <StatusBar style="auto" />
              <LanguageSync />
              <SessionGate>
                <AppStack />
              </SessionGate>
            </DirectionView>
          </SpecialistProvider>
        </SessionProvider>
      </LanguageProvider>
    </SafeAreaProvider>
  );
}
