import { configure } from "@testing-library/react-native";
import { resetRouter } from "./router";
import { secureStore } from "./secure-store";

jest.mock("../lib/config", () => ({
  ...jest.requireActual("../lib/config"),
  apiUrl: "http://api.test",
  authMode: "mock",
}));
jest.mock("expo-router", () => jest.requireActual("./router"));
jest.mock("expo-router/js-tabs", () => jest.requireActual("./router"));
jest.mock("expo-secure-store", () => jest.requireActual("./secure-store"));
jest.mock("expo-crypto", () => {
  let next = 0;
  return { randomUUID: () => `id-${++next}` };
});
jest.mock("react-native-safe-area-context", () => ({
  SafeAreaProvider: ({ children }: { children: unknown }) => children,
  useSafeAreaInsets: () => ({ top: 0, bottom: 0, left: 0, right: 0 }),
}));

// Screens wait on several awaited requests; the default second is too tight on a busy machine.
configure({ asyncUtilTimeout: 5_000 });

beforeEach(() => {
  secureStore.clear();
  resetRouter();
});
