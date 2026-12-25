import { fireEvent, screen, waitFor } from "@testing-library/react-native";
import * as ImagePicker from "expo-image-picker";
import About from "../app/setup/about";
import { specialist } from "../test-support/fixtures";
import { renderApp, serveAs } from "../test-support/render";
import { router, setParams } from "../test-support/router";
import { fail, noContent, ok, type Routes } from "../test-support/server";
import { profile } from "../test-support/specialist-fixtures";

jest.mock("expo-image-picker", () => ({ launchImageLibraryAsync: jest.fn() }));
jest.mock("../lib/upload-part", () => ({ uploadPart: () => new Blob(["photo"]) }));

const picked = () =>
  jest
    .mocked(ImagePicker.launchImageLibraryAsync)
    .mockResolvedValue({ canceled: false, assets: [{ uri: "file:///p.jpg", width: 1, height: 1 }] });

async function open(routes: Routes = {}, user = { ...specialist, fullName: null as string | null }) {
  const server = serveAs(user, {
    "GET /api/specialists/me": ok(profile({ photos: [{ fileId: "work-1", position: 0 }] })),
    ...routes,
  });
  await renderApp(<About />);
  await screen.findByRole("header", { name: "About you" });
  return server;
}

const press = (name: string) => fireEvent.press(screen.getByRole("button", { name }));

it("validates, saves the name and description and walks on", async () => {
  const server = await open({
    "PUT /api/users/me/profile": ok(specialist),
    "PUT /api/specialists/me/description": ok(profile()),
  });

  await press("Continue");
  expect(screen.getByText("Enter your full name.")).toBeOnTheScreen();
  expect(screen.getByText("Write 5 to 1000 characters.")).toBeOnTheScreen();

  await fireEvent.changeText(screen.getByLabelText("Full name"), " Mona ");
  await fireEvent.changeText(screen.getByLabelText("Description"), " I fix leaks ");
  await press("Continue");

  await waitFor(() => expect(router.push).toHaveBeenCalledWith("/setup/services"));
  expect(server.to("PUT /api/users/me/profile")[0]?.body).toEqual({ fullName: "Mona" });
  expect(server.to("PUT /api/specialists/me/description")[0]?.body).toEqual({ bio: "I fix leaks" });
});

it("returns to the caller when editing, and shows a failed save", async () => {
  setParams({ mode: "edit" });
  const server = await open({ "PUT /api/specialists/me/description": fail(500) }, specialist);
  jest.mocked(router.canGoBack).mockReturnValue(true);

  await fireEvent.changeText(screen.getByLabelText("Description"), "I fix leaks");
  await press("Save");
  expect(await screen.findByRole("alert")).toBeOnTheScreen();

  server.routes["PUT /api/specialists/me/description"] = ok(profile());
  await press("Save");

  await waitFor(() => expect(router.back).toHaveBeenCalled());
});

it("uploads a profile photo and a work photo, and removes one", async () => {
  picked();
  const server = await open({
    "POST /api/files/photos": ok({ fileId: "file-9" }),
    "PUT /api/users/me/photo": ok({ ...specialist, photoFileId: "file-9" }),
    "POST /api/specialists/me/photos": ok(profile()),
    "DELETE /api/specialists/me/photos/work-1": noContent,
  });

  await press("Add photo");
  expect(await screen.findByRole("button", { name: "Change photo" })).toBeOnTheScreen();
  expect(server.to("PUT /api/users/me/photo")[0]?.body).toEqual({ fileId: "file-9" });

  await press("Remove work photo 1");
  await waitFor(() => expect(server.to("DELETE /api/specialists/me/photos/work-1")).toHaveLength(1));

  await press("Add work photo");
  await waitFor(() => expect(server.to("POST /api/specialists/me/photos")[0]?.body).toEqual({ fileId: "file-9" }));
});

it.each([
  [413, "That photo is too large. Pick a smaller one."],
  [400, "We couldn't read that image. Use a JPEG, PNG or WebP photo."],
  [500, "Something went wrong. Please try again."],
])("explains an upload refused with %i", async (status, text) => {
  picked();
  await open({ "POST /api/files/photos": fail(status) });

  await press("Add work photo");

  expect(await screen.findByRole("alert")).toHaveTextContent(text);
});

it("does nothing when no photo is picked", async () => {
  jest.mocked(ImagePicker.launchImageLibraryAsync).mockResolvedValue({ canceled: true, assets: null });
  const server = await open();

  await press("Add photo");

  expect(server.to("POST /api/files/photos")).toEqual([]);
});
