import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from "react";
import { accountApi } from "./account-api";
import { endSession, loadStoredTokens, onSessionLost, storeSession } from "./token-session";
import type { AuthProvider, CurrentUserResponse, ExternalProviderName, SessionResponse } from "./account-types";
import { getExternalProvider } from "./auth";
import { ApiError } from "./http";

type SessionState =
  | { status: "loading"; user: null }
  | { status: "signedOut"; user: null }
  // Tokens are stored but the server could not say whose they are.
  | { status: "unreachable"; user: null; error: unknown }
  | { status: "signedIn"; user: CurrentUserResponse };

type SessionContextValue = SessionState & {
  signInWithPhone: (phone: string, code: string) => Promise<CurrentUserResponse>;
  signInWithProvider: (provider: ExternalProviderName) => Promise<CurrentUserResponse>;
  updateUser: (user: CurrentUserResponse) => void;
  refreshUser: () => Promise<void>;
  signOut: () => Promise<void>;
  retryRestore: () => void;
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

const signedOutState: SessionState = { status: "signedOut", user: null };
const loadingState: SessionState = { status: "loading", user: null };

async function restore(): Promise<SessionState> {
  // An unreadable token store counts as having no tokens.
  if (!(await loadStoredTokens().catch(() => false))) return signedOutState;
  try {
    return { status: "signedIn", user: await accountApi.getMe() };
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) return signedOutState;
    return { status: "unreachable", user: null, error };
  }
}

export function SessionProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<SessionState>(loadingState);
  const [attempt, setAttempt] = useState(0);

  const signedOut = useCallback(() => setState(signedOutState), []);

  useEffect(() => onSessionLost(signedOut), [signedOut]);

  useEffect(() => {
    let cancelled = false;
    void restore().then((next) => {
      if (!cancelled) setState(next);
    });
    return () => {
      cancelled = true;
    };
  }, [attempt]);

  const retryRestore = useCallback(() => {
    setState(loadingState);
    setAttempt((count) => count + 1);
  }, []);

  const startSession = useCallback(async (session: SessionResponse) => {
    await storeSession(session);
    setState({ status: "signedIn", user: session.user });
    return session.user;
  }, []);

  const signInWithPhone = useCallback(
    async (phone: string, code: string) => startSession(await accountApi.verifyOtp(phone, code)),
    [startSession],
  );

  const signInWithProvider = useCallback(
    async (provider: ExternalProviderName) => {
      const idToken = await getExternalProvider(provider).getIdToken();
      return startSession(await accountApi.signInExternal(provider, idToken));
    },
    [startSession],
  );

  const updateUser = useCallback((user: CurrentUserResponse) => setState({ status: "signedIn", user }), []);

  const refreshUser = useCallback(async () => updateUser(await accountApi.getMe()), [updateUser]);

  const signOut = useCallback(async () => {
    await endSession();
    signedOut();
  }, [signedOut]);

  const value = useMemo<SessionContextValue>(
    () => ({ ...state, signInWithPhone, signInWithProvider, updateUser, refreshUser, signOut, retryRestore }),
    [state, signInWithPhone, signInWithProvider, updateUser, refreshUser, signOut, retryRestore],
  );

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}

export function useSession(): SessionContextValue {
  const value = useContext(SessionContext);
  if (!value) throw new Error("useSession must be used inside SessionProvider");
  return value;
}
