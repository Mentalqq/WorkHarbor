import { render } from "@testing-library/react-native";
import type { ReactElement, ReactNode } from "react";
import type { CurrentUserResponse } from "../lib/account-types";
import type { Language } from "../lib/i18n";
import { LanguageProvider } from "../lib/language";
import { SessionProvider, useSession } from "../lib/session";
import { SpecialistProvider } from "../lib/specialist";
import { secureStore } from "./secure-store";
import { ok, serve, type Routes } from "./server";

function Restored({ children }: { children: ReactNode }) {
  return useSession().status === "loading" ? null : children;
}

function Providers({ children }: { children: ReactNode }) {
  return (
    <LanguageProvider>
      <SessionProvider>
        <SpecialistProvider>
          <Restored>{children}</Restored>
        </SpecialistProvider>
      </SessionProvider>
    </LanguageProvider>
  );
}

export const renderApp = (ui: ReactElement) => render(ui, { wrapper: Providers });

export function storeLanguage(language: Language) {
  secureStore.set("workharbor.language", language);
}

export function storeTokens() {
  secureStore.set("workharbor.accessToken", "access-old");
  secureStore.set("workharbor.refreshToken", "refresh-old");
}

export function serveAs(user: CurrentUserResponse, routes: Routes = {}) {
  storeTokens();
  storeLanguage("en");
  return serve({ "GET /api/users/me": ok(user), ...routes });
}
