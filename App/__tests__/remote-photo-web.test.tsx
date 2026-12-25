import { render, screen, waitFor } from "@testing-library/react-native";
import { RemotePhoto as WebPhoto } from "../components/RemotePhoto.web";
import { storeSession } from "../lib/token-session";
import { client, session } from "../test-support/fixtures";
import { fail, ok, serve } from "../test-support/server";

const thumbnail = "GET /api/files/photos/file-1";
const source = () => screen.getByLabelText("Work").props.source;

beforeEach(() => storeSession(session("old")));

it("on web fetches the bytes with the token and releases them on unmount", async () => {
  const create = jest.fn(() => "blob:photo");
  const revoke = jest.fn();
  Object.assign(URL, { createObjectURL: create, revokeObjectURL: revoke });
  const server = serve({
    [thumbnail]: (call) => (call.token === "access-new" ? ok(null) : fail(401)),
    "GET /api/users/me": (call) => (call.token === "access-new" ? ok(client) : fail(401)),
    "POST /api/auth/refresh": ok(session("new")),
  });

  const view = await render(<WebPhoto fileId="file-1" label="Work" style={null} />);
  await waitFor(() => expect(source()).toEqual({ uri: "blob:photo" }));
  await view.unmount();

  expect(server.to(thumbnail).map((call) => call.token)).toEqual(["access-old", "access-new"]);
  expect(revoke).toHaveBeenCalledWith("blob:photo");
});

it("on web shows nothing for a photo that cannot be read", async () => {
  const server = serve({ [thumbnail]: fail(404) });

  await render(<WebPhoto fileId="file-1" label="Work" style={null} />);
  await waitFor(() => expect(server.calls).toHaveLength(1));

  expect(source()).toBeUndefined();
});
