import { useState } from "react";
import { useAction } from "../../hooks/use-action";
import { useSetupFlow } from "../../hooks/use-setup-flow";
import { accountApi } from "../../lib/account-api";
import { ApiError } from "../../lib/http";
import { errorMessage } from "../../lib/errors";
import { filesApi } from "../../lib/files-api";
import { useTranslation } from "../../lib/language";
import { pickPhoto } from "../../lib/pick-photo";
import { useSession } from "../../lib/session";
import { useSpecialist } from "../../lib/specialist";
import { specialistApi, type SpecialistProfile } from "../../lib/specialist-api";
import { ErrorBanner } from "../ErrorBanner";
import { Heading } from "../Heading";
import { PrimaryButton } from "../PrimaryButton";
import { StepScreen } from "../StepScreen";
import { TextField } from "../TextField";
import { ProfilePhotoField } from "./ProfilePhotoField";
import { WorkPhotos } from "./WorkPhotos";

// Mirror SpecialistProfileEntity and UserEntity.
const MIN_BIO_LENGTH = 5;
const MAX_BIO_LENGTH = 1000;
const MAX_NAME_LENGTH = 100;

export function AboutForm({ profile }: { profile: SpecialistProfile }) {
  const { t } = useTranslation();
  const { user, updateUser } = useSession();
  const { setProfile, refresh } = useSpecialist();
  const flow = useSetupFlow("about");
  const [asksName] = useState(!user?.fullName);
  const [name, setName] = useState("");
  const [bio, setBio] = useState(profile.bio ?? "");
  const [attempted, setAttempted] = useState(false);
  const saving = useAction();
  const avatar = useAction();
  const work = useAction();

  const trimmedName = name.trim();
  const trimmedBio = bio.trim();
  const nameError = attempted && asksName && !trimmedName ? t("setup.about.nameRequired") : null;
  const bioError =
    attempted && trimmedBio.length < MIN_BIO_LENGTH
      ? t("setup.about.bioLength", { min: MIN_BIO_LENGTH, max: MAX_BIO_LENGTH })
      : null;

  function photoError(error: unknown) {
    if (error instanceof ApiError && error.status === 413) return t("setup.about.tooLarge");
    if (error instanceof ApiError && error.status === 400) return t("setup.about.badImage");
    return errorMessage(error, t);
  }

  function changeProfilePhoto() {
    void avatar.run(async () => {
      const photo = await pickPhoto(true);
      if (!photo) return;
      const { fileId } = await filesApi.uploadPhoto("profilePhoto", photo);
      updateUser(await accountApi.setPhoto(fileId));
      await refresh();
    });
  }

  function addWorkPhoto() {
    void work.run(async () => {
      const photo = await pickPhoto(false);
      if (!photo) return;
      const { fileId } = await filesApi.uploadPhoto("workPhoto", photo);
      setProfile(await specialistApi.addPhoto(fileId));
    });
  }

  function removeWorkPhoto(fileId: string) {
    void work.run(async () => {
      await specialistApi.removePhoto(fileId);
      await refresh();
    });
  }

  function submit() {
    setAttempted(true);
    if ((asksName && !trimmedName) || trimmedBio.length < MIN_BIO_LENGTH) return;
    void saving.run(async () => {
      if (asksName && trimmedName !== user?.fullName) updateUser(await accountApi.updateProfile(trimmedName));
      await specialistApi.setDescription(trimmedBio);
      await refresh();
      flow.done();
    });
  }

  return (
    <StepScreen
      step={flow.header}
      onBack={flow.back}
      footer={
        <PrimaryButton
          label={flow.submitLabel}
          onPress={submit}
          loading={saving.busy}
          disabled={avatar.busy || work.busy}
        />
      }
    >
      <Heading title={t("setup.about.title")}>{t("setup.about.subtitle")}</Heading>
      {asksName ? (
        <TextField
          label={t("setup.about.name")}
          value={name}
          onChangeText={setName}
          maxLength={MAX_NAME_LENGTH}
          error={nameError}
        />
      ) : null}
      <TextField
        label={t("setup.about.bio")}
        value={bio}
        onChangeText={setBio}
        placeholder={t("setup.about.bioPlaceholder")}
        maxLength={MAX_BIO_LENGTH}
        multiline
        error={bioError}
      />
      <ProfilePhotoField
        fileId={user?.photoFileId ?? null}
        externalUrl={user?.externalPhotoUrl ?? null}
        busy={avatar.busy}
        onPick={changeProfilePhoto}
      />
      <ErrorBanner message={photoError(avatar.error)} />
      <WorkPhotos photos={profile.photos} busy={work.busy} onAdd={addWorkPhoto} onRemove={removeWorkPhoto} />
      <ErrorBanner message={photoError(work.error)} />
      <ErrorBanner message={errorMessage(saving.error, t)} />
    </StepScreen>
  );
}
