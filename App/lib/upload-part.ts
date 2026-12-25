import { File } from "expo-file-system";
import type { PickedPhoto } from "./files-api";

// expo/fetch cannot send React Native's { uri } form parts; its File is a readable Blob.
export function uploadPart(photo: PickedPhoto): Blob {
  return new File(photo.uri);
}
