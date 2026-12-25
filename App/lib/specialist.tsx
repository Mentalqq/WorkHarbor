import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from "react";
import { ApiError } from "./http";
import { useSession } from "./session";
import { specialistApi, type SpecialistProfile } from "./specialist-api";

export type ProfileState =
  | { status: "loading" }
  | { status: "error"; error: unknown }
  | { status: "missing" }
  | { status: "ready"; profile: SpecialistProfile };

type SpecialistContextValue = {
  state: ProfileState;
  reload: () => void;
  refresh: () => Promise<void>;
  setProfile: (profile: SpecialistProfile) => void;
};

const SpecialistContext = createContext<SpecialistContextValue | null>(null);
const loading: ProfileState = { status: "loading" };

async function fetchState(): Promise<ProfileState> {
  try {
    return { status: "ready", profile: await specialistApi.getProfile() };
  } catch (error) {
    if (error instanceof ApiError && error.status === 404) return { status: "missing" };
    return { status: "error", error };
  }
}

export function SpecialistProvider({ children }: { children: ReactNode }) {
  const { user } = useSession();
  const ownerId = user?.role === "specialist" && user.isRegistrationComplete ? user.id : null;
  const [entry, setEntry] = useState<{ ownerId: string; state: ProfileState } | null>(null);
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    if (!ownerId) return undefined;
    let cancelled = false;
    void fetchState().then((state) => {
      if (!cancelled) setEntry({ ownerId, state });
    });
    return () => {
      cancelled = true;
    };
  }, [ownerId, attempt]);

  const reload = useCallback(() => {
    setEntry(null);
    setAttempt((count) => count + 1);
  }, []);

  const setProfile = useCallback(
    (profile: SpecialistProfile) => {
      if (ownerId) setEntry({ ownerId, state: { status: "ready", profile } });
    },
    [ownerId],
  );

  const refresh = useCallback(async () => setProfile(await specialistApi.getProfile()), [setProfile]);

  const state = entry && entry.ownerId === ownerId ? entry.state : loading;
  const value = useMemo(() => ({ state, reload, refresh, setProfile }), [state, reload, refresh, setProfile]);

  return <SpecialistContext.Provider value={value}>{children}</SpecialistContext.Provider>;
}

export function useSpecialist(): SpecialistContextValue {
  const value = useContext(SpecialistContext);
  if (!value) throw new Error("useSpecialist must be used inside SpecialistProvider");
  return value;
}
