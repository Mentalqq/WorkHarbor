import { authorized, authorizedSource } from "./token-session";
import { uploadPart } from "./upload-part";

export type PhotoPurpose = "profilePhoto" | "workPhoto";

// `file` is set on web only.
export type PickedPhoto = { uri: string; name: string; file?: Blob };

export const filesApi = {
  uploadPhoto: (purpose: PhotoPurpose, photo: PickedPhoto) => {
    const form = new FormData();
    form.append("Purpose", purpose);
    form.append("File", uploadPart(photo), photo.name);
    return authorized<{ fileId: string }>("POST", "/api/files/photos", form);
  },
  thumbnailSource: (fileId: string) => authorizedSource(`/api/files/photos/${fileId}?variant=thumbnail`),
};
