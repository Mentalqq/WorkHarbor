import { useEffect, type ReactNode } from "react";
import { Pressable, Text, View } from "react-native";

export const router = {
  push: jest.fn(),
  replace: jest.fn(),
  back: jest.fn(),
  dismissTo: jest.fn(),
  canGoBack: jest.fn(),
};

let params: Record<string, string> = {};

export function setParams(next: Record<string, string>) {
  params = next;
}

export function resetRouter() {
  params = {};
}

export function useLocalSearchParams() {
  return params;
}

export function useFocusEffect(effect: () => void | (() => void)) {
  useEffect(effect, [effect]);
}

export function Redirect({ href }: { href: string }) {
  return <Text>{`redirect:${href}`}</Text>;
}

export function Stack() {
  return <Text>navigator</Text>;
}

type TabOptions = { title: string; href?: null; tabBarBadge?: number; tabBarIcon: (props: object) => ReactNode };

export function Tabs({ children, screenListeners }: { children: ReactNode; screenListeners: { focus: () => void } }) {
  return (
    <View>
      <Pressable accessibilityRole="button" accessibilityLabel="focus a tab" onPress={screenListeners.focus} />
      {children}
    </View>
  );
}

Tabs.Screen = function Screen({ options }: { options: TabOptions }) {
  if (options.href === null) return null;
  return (
    <View>
      {options.tabBarIcon({ color: "black", size: 24 })}
      <Text>{options.tabBarBadge ? `${options.title} (${options.tabBarBadge})` : options.title}</Text>
    </View>
  );
};
