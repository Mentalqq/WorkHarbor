import * as ImagePicker from "expo-image-picker";
import type { PickedPhoto } from "./files-api";

// `quality` below 1 re-encodes, which also turns an iOS HEIC into the JPEG the server accepts.
export async function pickPhoto(square: boolean): Promise<PickedPhoto | null> {
  const result = await ImagePicker.launchImageLibraryAsync({
    mediaTypes: ["images"],
    quality: 0.8,
    allowsEditing: square,
    aspect: [1, 1],
  });
  const asset = result.canceled ? undefined : result.assets[0];
  return asset ? { uri: asset.uri, name: asset.fileName ?? "photo.jpg", file: asset.file } : null;
}
