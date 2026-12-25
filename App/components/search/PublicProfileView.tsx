import { router } from "expo-router";
import { useCallback } from "react";
import { ScrollView, StyleSheet, Text, View } from "react-native";
import { ContentText } from "../ContentText";
import { usePullToRefresh } from "../../hooks/use-pull-to-refresh";
import { useResource } from "../../hooks/use-resource";
import { useSaveToggle } from "../../hooks/use-save-toggle";
import { differsFromDevice } from "../../lib/dates";
import { errorMessage } from "../../lib/errors";
import { formatTime, fromWindows, toMinutes } from "../../lib/hours";
import { useTranslation } from "../../lib/language";
import { leaveScreen } from "../../lib/leave-screen";
import { formatMoney } from "../../lib/money";
import type { PublicProfile } from "../../lib/search-api";
import { useSession } from "../../lib/session";
import { specialistApi } from "../../lib/specialist-api";
import { radius, size, space, typography, useStyles, type Theme } from "../../lib/theme";
import { catalogName } from "../../lib/catalog-names";
import { tradeNames } from "../../lib/trade-names";
import { Avatar } from "../Avatar";
import { ErrorBanner } from "../ErrorBanner";
import { PrimaryButton } from "../PrimaryButton";
import { RemotePhoto } from "../RemotePhoto";
import { StepScreen } from "../StepScreen";
import { SaveButton } from "./SaveButton";

type Props = {
  profile: PublicProfile;
  refresh: () => Promise<void>;
  update: (change: (profile: PublicProfile) => PublicProfile) => void;
};

export function PublicProfileView({ profile, refresh, update }: Props) {
  const { t, language } = useTranslation();
  const { styles } = useStyles(createStyles);
  const { user } = useSession();
  const trades = useResource(specialistApi.getTrades);
  const apply = useCallback(
    (_: string, isSaved: boolean) => update((current) => ({ ...current, isSaved })),
    [update],
  );
  const save = useSaveToggle(apply);
  const refreshControl = usePullToRefresh(refresh);
  const catalog = trades.state.status === "ready" ? trades.state.data : [];
  const name = profile.fullName ?? t("specialist.unnamed");
  const days = fromWindows(profile.availability).filter((day) => day.enabled);
  const canBook = profile.services.length > 0 && days.length > 0;

  return (
    <StepScreen
      step={null}
      onBack={() => leaveScreen(user)}
      refreshControl={refreshControl}
      footer={
        user?.role === "client" ? (
          <PrimaryButton
            label={t("specialist.book")}
            disabled={!canBook}
            onPress={() => router.push(`/specialist/${profile.id}/book`)}
          />
        ) : null
      }
    >
      <View style={styles.identity}>
        <Avatar name={name} photoFileId={profile.photoFileId} externalPhotoUrl={profile.externalPhotoUrl} large />
        <View style={styles.names}>
          <ContentText accessibilityRole="header" style={styles.name}>
            {name}
          </ContentText>
          <ContentText style={styles.muted}>{profile.cityName}</ContentText>
          <ContentText style={styles.trades}>{tradeNames(catalog, profile.tradeIds, language)}</ContentText>
          <ContentText style={styles.muted}>{t("specialist.noReviews")}</ContentText>
        </View>
        <SaveButton name={name} saved={profile.isSaved} onToggle={(saved) => void save.toggle(profile.id, saved)} />
      </View>
      <ErrorBanner message={errorMessage(save.error, t)} />
      <ErrorBanner message={trades.state.status === "error" ? errorMessage(trades.state.error, t) : null} />

      {profile.bio ? (
        <View style={styles.section}>
          <Text style={styles.heading}>{t("specialist.about")}</Text>
          <ContentText style={styles.body}>{profile.bio}</ContentText>
        </View>
      ) : null}

      {profile.photos.length > 0 ? (
        <View style={styles.section}>
          <Text style={styles.heading}>{t("specialist.photos")}</Text>
          <ScrollView horizontal contentContainerStyle={styles.photos}>
            {[...profile.photos]
              .sort((a, b) => a.position - b.position)
              .map((photo) => (
                <RemotePhoto
                  key={photo.fileId}
                  fileId={photo.fileId}
                  label={t("specialist.photo", { name })}
                  style={styles.photo}
                />
              ))}
          </ScrollView>
        </View>
      ) : null}

      <View style={styles.section}>
        <Text style={styles.heading}>{t("specialist.services")}</Text>
        {profile.services.map((service) => (
          <View key={service.id} style={styles.line}>
            <Text style={styles.lineLabel}>{catalogName(language, service.key, service.name)}</Text>
            <Text style={styles.lineValue}>{formatMoney(service.price, profile.currencyCode, language)}</Text>
          </View>
        ))}
      </View>

      <View style={styles.section}>
        <Text style={styles.heading}>{t("specialist.hours")}</Text>
        {days.length === 0 ? <ContentText style={styles.muted}>{t("specialist.noHours")}</ContentText> : null}
        {days.length > 0 && differsFromDevice(profile.timeZoneId, new Date().toISOString()) ? (
          <ContentText style={styles.muted}>{t("setup.hours.timeZone", { zone: profile.timeZoneId })}</ContentText>
        ) : null}
        {profile.availability.map((window) => {
          const start = toMinutes(window.start);
          const end = toMinutes(window.end);
          return (
            <View key={`${window.dayOfWeek}${window.start}`} style={styles.line}>
              <Text style={styles.lineLabel}>{t(`day.${window.dayOfWeek}`)}</Text>
              <Text style={styles.lineValue}>
                {`\u2066${formatTime(start)} - ${formatTime(end)}${end < start ? " +1" : ""}\u2069`}
              </Text>
            </View>
          );
        })}
      </View>

      <View style={styles.section}>
        <Text style={styles.heading}>{t("specialist.payments")}</Text>
        {profile.paymentMethods.map((method) => (
          <ContentText key={method} style={styles.body}>
            {t(method === "inapp" ? "specialist.inapp" : `setup.payments.${method}`)}
          </ContentText>
        ))}
      </View>
    </StepScreen>
  );
}

function createStyles(theme: Theme) {
  const { color } = theme;
  return StyleSheet.create({
    identity: { flexDirection: "row", alignItems: "flex-start", gap: space[14] },
    names: { flex: 1, minWidth: 0, gap: space[4] },
    name: { ...typography.title, color: color.ink },
    trades: { ...typography.label, color: color.accentText },
    muted: { ...typography.body, color: color.muted },
    section: { gap: space[8] },
    heading: { ...typography.cardTitle, color: color.ink },
    body: { ...typography.body, color: color.ink },
    photos: { gap: space[10] },
    photo: { width: size.photo, height: size.photo, borderRadius: radius.control, backgroundColor: color.surface },
    line: { flexDirection: "row", justifyContent: "space-between", gap: space[12] },
    lineLabel: { ...typography.body, color: color.ink, flex: 1, minWidth: 0 },
    lineValue: { ...typography.bodyBold, color: color.ink },
  });
}
