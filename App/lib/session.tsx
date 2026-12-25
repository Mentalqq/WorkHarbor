import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from "react";
import {
  api,
  endSession,
  loadStoredTokens,
  onSessionLost,
  storeSession,
  type AuthProvider,
  type CurrentUserResponse,
  type ExternalProviderName,
  type SessionResponse,
} from "./api";
import { getExternalProvider } from "./auth";

type SessionState =
  | { status: "loading"; user: null }
  | { status: "signedOut"; user: null }
  | { status: "signedIn"; user: CurrentUserResponse };

type SessionContextValue = SessionState & {
  signInWithPhone: (phone: string, code: string) => Promise<CurrentUserResponse>;
  signInWithProvider: (provider: ExternalProviderName) => Promise<CurrentUserResponse>;
  updateUser: (user: CurrentUserResponse) => void;
  refreshUser: () => Promise<void>;
  signOut: () => Promise<void>;
};

const SessionContext = createContext<SessionContextValue | null>(null);

export const routes = {
  signIn: "/(auth)/sign-in",
  phone: "/(auth)/phone",
  role: "/(onboarding)/role",
  location: "/(onboarding)/location",
  locationConfirm: "/(onboarding)/location-confirm",
  search: "/search",
  bookings: "/bookings",
} as const;

export function homeFor(user: CurrentUserResponse | null) {
  return user?.role === "specialist" ? routes.bookings : routes.search;
}

export function destinationFor(user: CurrentUserResponse | null): (typeof routes)[keyof typeof routes] {
  if (!user) return routes.signIn;
  if (user.provider === "phone" && !user.fullName) return routes.phone;
  if (!user.role) return routes.role;
  if (!user.location) return routes.location;
  // Server-computed rule; a mismatch with the checks above parks the user on role rather than looping.
  return user.isRegistrationComplete ? homeFor(user) : routes.role;
}

// Phone sign-up has an extra OTP step, so every later step counter shifts by one.
export function registrationStep(provider: AuthProvider, step: "role" | "location"): { current: number; total: number } {
  const isPhone = provider === "phone";
  const total = isPhone ? 3 : 2;
  return { current: step === "role" ? total - 1 : total, total };
}

export function SessionProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<SessionState>({ status: "loading", user: null });

  const signedOut = useCallback(() => setState({ status: "signedOut", user: null }), []);

  useEffect(() => {
    let cancelled = false;

    async function restore() {
      let next: SessionState = { status: "signedOut", user: null };
      try {
        if (await loadStoredTokens()) next = { status: "signedIn", user: await api.getMe() };
      } catch {
        // Unreachable server: stay signed out but keep the stored tokens so the next launch can restore.
      }
      if (!cancelled) setState(next);
    }

    void restore();
    const unsubscribe = onSessionLost(signedOut);
    return () => {
      cancelled = true;
      unsubscribe();
    };
  }, [signedOut]);

  const startSession = useCallback(async (session: SessionResponse) => {
    await storeSession(session);
    setState({ status: "signedIn", user: session.user });
    return session.user;
  }, []);

  const signInWithPhone = useCallback(
    async (phone: string, code: string) => startSession(await api.verifyOtp(phone, code)),
    [startSession],
  );

  const signInWithProvider = useCallback(
    async (provider: ExternalProviderName) => {
      const idToken = await getExternalProvider(provider).getIdToken();
      return startSession(await api.signInExternal(provider, idToken));
    },
    [startSession],
  );

  const updateUser = useCallback((user: CurrentUserResponse) => setState({ status: "signedIn", user }), []);

  const refreshUser = useCallback(async () => updateUser(await api.getMe()), [updateUser]);

  const signOut = useCallback(async () => {
    await endSession();
    signedOut();
  }, [signedOut]);

  const value = useMemo<SessionContextValue>(
    () => ({ ...state, signInWithPhone, signInWithProvider, updateUser, refreshUser, signOut }),
    [state, signInWithPhone, signInWithProvider, updateUser, refreshUser, signOut],
  );

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}

export function useSession(): SessionContextValue {
  const value = useContext(SessionContext);
  if (!value) throw new Error("useSession must be used inside SessionProvider");
  return value;
}
