import { useEffect, useRef } from "react";
import { accountApi } from "../lib/account-api";
import { isLanguage } from "../lib/i18n";
import { useTranslation } from "../lib/language";
import { useSession } from "../lib/session";

// A new server value wins (sign-in, restore); a later local change is pushed to the server.
export function LanguageSync() {
  const { user, updateUser } = useSession();
  const { language, setLanguage } = useTranslation();
  const seenServerValue = useRef<string | null>(null);

  useEffect(() => {
    if (!user) return;
    const serverValue = `${user.id}:${user.language}`;
    const isNewServerValue = serverValue !== seenServerValue.current;
    seenServerValue.current = serverValue;
    if (user.language === language) return;
    if (isNewServerValue && isLanguage(user.language)) {
      setLanguage(user.language);
      return;
    }

    let cancelled = false;
    accountApi
      .updateLanguage(language)
      .then((updated) => {
        if (!cancelled) updateUser(updated);
      })
      .catch(() => undefined);
    return () => {
      cancelled = true;
    };
  }, [user, language, setLanguage, updateUser]);

  return null;
}
