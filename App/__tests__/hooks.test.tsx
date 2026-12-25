import { act, renderHook } from "@testing-library/react-native";
import { AppState, type AppStateStatus } from "react-native";
import { useAction } from "../hooks/use-action";
import { usePagedList } from "../hooks/use-paged-list";
import { usePolling } from "../hooks/use-polling";
import { usePullToRefresh } from "../hooks/use-pull-to-refresh";
import { useResource } from "../hooks/use-resource";
import { useUnreadCount } from "../hooks/use-unread-count";
import { conversationsApi } from "../lib/conversations-api";
import type { Page } from "../lib/paging";
import { deferred } from "../test-support/deferred";

let mockStatus = "signedIn";
jest.mock("../lib/session", () => ({ useSession: () => ({ status: mockStatus }) }));

const wait = (ms: number) => act(() => jest.advanceTimersByTimeAsync(ms));
const pageOf = (total: number, page: number): Page<number> => ({ items: [page], page, pageSize: 20, total });

beforeEach(() => jest.useFakeTimers());
afterEach(() => jest.useRealTimers());

function watchAppState() {
  let change: (state: AppStateStatus) => void = () => undefined;
  jest.spyOn(AppState, "addEventListener").mockImplementation((_type, listener) => {
    change = listener;
    return { remove: jest.fn() };
  });
  return (state: AppStateStatus) => act(async () => change(state));
}

describe("usePolling", () => {
  it("runs at once and then after each interval, pausing in the background", async () => {
    const setAppState = watchAppState();
    const task = jest.fn(() => Promise.resolve());
    const { unmount } = await renderHook(() => usePolling(task, 1_000));

    await wait(2_000);
    expect(task).toHaveBeenCalledTimes(3);
    await setAppState("background");
    await wait(5_000);
    expect(task).toHaveBeenCalledTimes(3);
    await setAppState("active");
    expect(task).toHaveBeenCalledTimes(4);

    await unmount();
    await wait(5_000);
    expect(task).toHaveBeenCalledTimes(4);
  });

  it("keeps going after a failed run", async () => {
    const task = jest.fn(() => Promise.reject(new Error("offline")));
    await renderHook(() => usePolling(task, 1_000));

    await wait(2_000);

    expect(task).toHaveBeenCalledTimes(3);
  });

  it("can wait one interval first, and can be off", async () => {
    const task = jest.fn(() => Promise.resolve());
    const { rerender } = await renderHook(({ every }: { every: number | null }) => usePolling(task, every, false), {
      initialProps: { every: 1_000 },
    });

    expect(task).not.toHaveBeenCalled();
    await wait(1_000);
    expect(task).toHaveBeenCalledTimes(1);
    await rerender({ every: null });
    await wait(5_000);
    expect(task).toHaveBeenCalledTimes(1);
  });
});

describe("useUnreadCount", () => {
  afterEach(() => {
    mockStatus = "signedIn";
  });

  it.each(["loading", "signedOut", "unreachable"])("asks nothing while %s", async (status) => {
    mockStatus = status;
    const unread = jest.spyOn(conversationsApi, "unreadCount");

    await renderHook(useUnreadCount);
    await wait(60_000);

    expect(unread).not.toHaveBeenCalled();
  });

  it("polls the count and keeps the last one when a poll fails", async () => {
    jest
      .spyOn(conversationsApi, "unreadCount")
      .mockResolvedValueOnce({ count: 3 })
      .mockRejectedValue(new Error("offline"));
    const { result } = await renderHook(useUnreadCount);
    await wait(0);

    expect(result.current.count).toBe(3);
    await wait(30_000);
    expect(result.current.count).toBe(3);
  });
});

describe("usePagedList", () => {
  it("goes back to page 1 for a new source, and to the last page when the list shrinks", async () => {
    let total = 60;
    const first = (page: number) => Promise.resolve(pageOf(total, page));
    const second = (page: number) => Promise.resolve(pageOf(total, page));
    const { result, rerender } = await renderHook(({ source }: { source: typeof first }) => usePagedList(source), {
      initialProps: { source: first },
    });
    await wait(0);
    expect(result.current.pages).toBe(3);

    await act(async () => result.current.setPage(3));
    await wait(0);
    expect(result.current.page).toBe(3);
    total = 25;
    await act(() => result.current.refresh());
    await wait(0);
    expect(result.current.page).toBe(2);

    await rerender({ source: second });
    await wait(0);
    expect(result.current.page).toBe(1);
  });
});

describe("useResource", () => {
  it("keeps the data when a refresh fails, and drops a stale answer", async () => {
    const load = jest.fn<Promise<string>, []>().mockResolvedValue("first");
    const { result } = await renderHook(() => useResource(load));
    await wait(0);

    load.mockRejectedValueOnce(new Error("offline"));
    await act(() => result.current.refresh());
    expect(result.current.state).toMatchObject({ status: "ready", data: "first", refreshError: expect.any(Error) });

    const slow = deferred<string>();
    load.mockReturnValueOnce(slow.promise).mockResolvedValueOnce("newest");
    await act(async () => {
      void result.current.refresh();
      await result.current.refresh();
      slow.resolve("stale");
    });
    expect(result.current.state).toMatchObject({ data: "newest" });

    await act(async () => result.current.update((text) => `${text}!`));
    expect(result.current.state).toMatchObject({ data: "newest!" });
  });
});

describe("useAction", () => {
  it("refuses a second run while one is in flight", async () => {
    const first = deferred<void>();
    const action = jest.fn(() => first.promise);
    const { result } = await renderHook(useAction);

    await act(async () => {
      void result.current.run(action);
      void result.current.run(action);
    });

    expect(action).toHaveBeenCalledTimes(1);
    expect(result.current.busy).toBe(true);
    await act(async () => first.resolve());
    expect(result.current.busy).toBe(false);
  });
});

describe("usePullToRefresh", () => {
  it("spins until the refresh finishes", async () => {
    const pending = deferred<void>();
    const refresh = jest.fn(() => pending.promise);
    const { result } = await renderHook(() => usePullToRefresh(refresh));

    await act(async () => result.current.props.onRefresh?.());
    expect(result.current.props.refreshing).toBe(true);
    await act(async () => pending.resolve());

    expect(result.current.props.refreshing).toBe(false);
    expect(refresh).toHaveBeenCalledTimes(1);
  });
});
