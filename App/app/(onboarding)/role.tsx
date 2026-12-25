import { router } from "expo-router";
import { useState } from "react";
import { ErrorBanner } from "../../components/ErrorBanner";
import { Heading } from "../../components/Heading";
import { PrimaryButton } from "../../components/PrimaryButton";
import { RoleCards } from "../../components/RoleCards";
import { StepScreen } from "../../components/StepScreen";
import { accountApi } from "../../lib/account-api";
import type { Role } from "../../lib/account-types";
import { brand } from "../../lib/brand";
import { resolveFormError } from "../../lib/errors";
import { useTranslation } from "../../lib/language";
import { destinationFor, registrationStep, useSession } from "../../lib/session";

export default function RoleStep() {
  const { t } = useTranslation();
  const { user, updateUser, signOut } = useSession();
  const [role, setRole] = useState<Role | null>(user?.role ?? null);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<unknown>(null);

  if (!user) return null;

  async function submit() {
    if (!role) return;
    setSaving(true);
    setError(null);
    try {
      const updated = await accountApi.updateRole(role);
      updateUser(updated);
      router.replace(destinationFor(updated));
    } catch (failure) {
      setError(failure);
      setSaving(false);
    }
  }

  return (
    <StepScreen
      step={registrationStep(user.provider, "role")}
      onBack={() => void signOut()}
      footer={
        <PrimaryButton label={t("common.continue")} onPress={() => void submit()} disabled={!role} loading={saving} />
      }
    >
      <Heading title={t("role.title", { brand: brand.name })}>{t("role.subtitle")}</Heading>
      <RoleCards value={role} onChange={setRole} />
      <ErrorBanner message={resolveFormError(error, [], t).banner} />
    </StepScreen>
  );
}
