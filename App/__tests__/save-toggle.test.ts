import { act, renderHook } from "@testing-library/react-native";
import { useSaveToggle } from "../hooks/use-save-toggle";
import { ApiError } from "../lib/http";
import { searchApi } from "../lib/search-api";

it("shows the new value at once and puts the old one back when the server refuses", async () => {
  const refusal = new ApiError(500, "Server error", {});
  jest.spyOn(searchApi, "setSaved").mockRejectedValue(refusal);
  const apply = jest.fn();
  const { result } = await renderHook(() => useSaveToggle(apply));

  await act(() => result.current.toggle("specialist-1", true));

  expect(apply.mock.calls).toEqual([
    ["specialist-1", true],
    ["specialist-1", false],
  ]);
  expect(result.current.error).toBe(refusal);
});
