import { authorized } from "./token-session";

export type NotificationCategory = "newjobrequests" | "messages" | "bookingupdates" | "promotions";
export type CategoryPreference = { category: NotificationCategory; push: boolean; sound: boolean };
export type NotificationPreferences = { categories: CategoryPreference[] };

export const notificationsApi = {
  get: () => authorized<NotificationPreferences>("GET", "/api/notification-preferences"),
  set: (categories: CategoryPreference[]) =>
    authorized<NotificationPreferences>("PUT", "/api/notification-preferences", { categories }),
};
