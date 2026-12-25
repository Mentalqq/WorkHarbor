import { accountApi } from "../lib/account-api";
import { ApiError } from "../lib/http";
import { hideThenBecomeClient, isListedInSearch } from "../lib/role-switch";
import { specialistApi } from "../lib/specialist-api";
import { user } from "../test-support/fixtures";
import { profile } from "../test-support/specialist-fixtures";

it("hides the profile before it changes the role", async () => {
  const calls: string[] = [];
  jest.spyOn(specialistApi, "setVisibility").mockImplementation(async () => {
    calls.push("hide");
    return profile({ isHidden: true });
  });
  jest.spyOn(accountApi, "updateRole").mockImplementation(async () => {
    calls.push("role");
    return user;
  });

  await hideThenBecomeClient();

  expect(calls).toEqual(["hide", "role"]);
});

it("keeps the role when hiding fails", async () => {
  jest.spyOn(specialistApi, "setVisibility").mockRejectedValue(new ApiError(0, "offline", {}));
  const updateRole = jest.spyOn(accountApi, "updateRole");

  await expect(hideThenBecomeClient()).rejects.toThrow("offline");

  expect(updateRole).not.toHaveBeenCalled();
});

it.each([
  [profile({ status: "live" }), true],
  [profile({ status: "live", isHidden: true }), false],
  [profile({ status: "draft" }), false],
])("asks first only for a profile clients can find", async (current, listed) => {
  jest.spyOn(specialistApi, "getProfile").mockResolvedValue(current);

  await expect(isListedInSearch()).resolves.toBe(listed);
});

it("treats a missing profile as not listed, and passes other errors on", async () => {
  const get = jest.spyOn(specialistApi, "getProfile").mockRejectedValue(new ApiError(404, "Not found.", {}));
  await expect(isListedInSearch()).resolves.toBe(false);

  get.mockRejectedValue(new ApiError(500, "Server error", {}));
  await expect(isListedInSearch()).rejects.toThrow("Server error");
});
