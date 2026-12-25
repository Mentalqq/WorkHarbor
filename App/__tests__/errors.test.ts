import { ApiError } from "../lib/http";
import { ConfigError } from "../lib/config";
import { resolveFormError } from "../lib/errors";
import { translate, type Translate } from "../lib/i18n";

const t: Translate = (key, params) => translate("en", key, params);
const resolve = (error: unknown) => resolveFormError(error, ["phone", "fullName"], t);

describe("resolveFormError", () => {
  it("is empty without an error", () => {
    expect(resolve(null)).toEqual({ fields: {}, banner: null });
  });

  it("matches server field names case-insensitively", () => {
    const error = new ApiError(400, "Invalid", { FullName: ["Too long", "second"] });

    expect(resolve(error)).toEqual({ fields: { fullName: "Too long" }, banner: null });
  });

  it("shows a banner when no error belongs to a field on the form", () => {
    expect(resolve(new ApiError(400, "Invalid", { other: ["x"] })).banner).toBe(t("error.generic"));
  });

  it.each([
    [new ApiError(0, null, {}), t("error.network")],
    [new ApiError(429, null, {}, 30), t("error.tooManyRequests", { seconds: 30 })],
    [new ApiError(429, null, {}, 0), t("error.tooManyRequestsGeneric")],
    [new ApiError(429, null, {}), t("error.tooManyRequestsGeneric")],
    [new ConfigError("Set the API url."), "Set the API url."],
    [new Error("boom"), t("error.generic")],
  ])("maps %s to its banner", (error, banner) => {
    expect(resolve(error)).toEqual({ fields: {}, banner });
  });
});
