import { useRef, useState } from "react";
import { Image, type ImageStyle, type StyleProp } from "react-native";
import { accountApi } from "../lib/account-api";
import { filesApi } from "../lib/files-api";

type Props = { fileId: string; label: string; style: StyleProp<ImageStyle> };

// Give it `key={fileId}`: the source is read once.
export function RemotePhoto({ fileId, label, style }: Props) {
  const [source, setSource] = useState(() => filesApi.thumbnailSource(fileId));
  const retried = useRef(false);

  // <Image> cannot refresh an expired token itself; any authorized call does, then the source is rebuilt.
  function retryOnce() {
    if (retried.current) return;
    retried.current = true;
    accountApi
      .getMe()
      .then(() => setSource(filesApi.thumbnailSource(fileId)))
      .catch(() => undefined);
  }

  return <Image accessibilityLabel={label} source={source} style={style} onError={retryOnce} />;
}
