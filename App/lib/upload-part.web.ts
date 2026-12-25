import type { PickedPhoto } from "./files-api";

export function uploadPart(photo: PickedPhoto): Blob {
  if (!photo.file) throw new Error("A picked photo on web carries its File.");
  return photo.file;
}
