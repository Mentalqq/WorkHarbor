import { useEffect } from "react";
import { api } from "../lib/api";
import { isLanguage } from "../lib/i18n";
import { useTranslation } from "../lib/language";
import { useSession } from "../lib/session";

// The server value wins when set; otherwise the chosen language is pushed once (a failed push retries on the next change).
export function LanguageSync() {
  const { user, updateUser } = useSession();
  const { language, setLanguage } = useTranslation();

  useEffect(() => {
    if (!user) return;
    if (isLanguage(user.language)) {
      if (user.language !== language) setLanguage(user.language);
      return;
    }

    let cancelled = false;
    api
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
