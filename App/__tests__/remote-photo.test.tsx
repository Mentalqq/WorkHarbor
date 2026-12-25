import { fireEvent, render, screen, waitFor } from "@testing-library/react-native";
import { RemotePhoto } from "../components/RemotePhoto";
import { storeSession } from "../lib/token-session";
import { client, session } from "../test-support/fixtures";
import { fail, ok, serve } from "../test-support/server";

const source = () => screen.getByLabelText("Work").props.source;

beforeEach(() => storeSession(session("old")));

it("renews the token once when the image fails, then reloads it with the new one", async () => {
  const server = serve({
    "GET /api/users/me": (call) => (call.token === "access-new" ? ok(client) : fail(401)),
    "POST /api/auth/refresh": ok(session("new")),
  });
  await render(<RemotePhoto fileId="file-1" label="Work" style={null} />);
  expect(source()).toEqual({
    uri: "http://api.test/api/files/photos/file-1?variant=thumbnail",
    headers: { Authorization: "Bearer access-old" },
  });

  await fireEvent(screen.getByLabelText("Work"), "error");
  await waitFor(() => expect(source().headers).toEqual({ Authorization: "Bearer access-new" }));
  await fireEvent(screen.getByLabelText("Work"), "error");

  expect(server.to("GET /api/users/me")).toHaveLength(2);
});
