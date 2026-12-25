import { useEffect, useState } from "react";
import { Image, type ImageStyle, type StyleProp } from "react-native";
import { accountApi } from "../lib/account-api";
import { filesApi } from "../lib/files-api";

type Props = { fileId: string; label: string; style: StyleProp<ImageStyle> };

async function load(fileId: string): Promise<Response> {
  const { uri, headers } = filesApi.thumbnailSource(fileId);
  return fetch(uri, { headers });
}

// react-native-web drops <Image> source headers, so the bytes are fetched and shown from an object URL.
export function RemotePhoto({ fileId, label, style }: Props) {
  const [url, setUrl] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;
    let created: string | null = null;
    void (async () => {
      let response = await load(fileId);
      if (response.status === 401) {
        await accountApi.getMe();
        response = await load(fileId);
      }
      if (!response.ok) return;
      const blob = await response.blob();
      if (cancelled) return;
      created = URL.createObjectURL(blob);
      setUrl(created);
    })().catch(() => undefined);
    return () => {
      cancelled = true;
      if (created) URL.revokeObjectURL(created);
    };
  }, [fileId]);

  return <Image accessibilityLabel={label} source={url ? { uri: url } : undefined} style={style} />;
}
