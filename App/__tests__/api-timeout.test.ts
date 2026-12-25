import { send } from "../lib/http";

// Headers arrive at once; the body never does, and nothing rejects it on abort.
function answerWith(status: number, json: () => Promise<unknown>) {
  return jest
    .spyOn(globalThis, "fetch")
    .mockResolvedValue({ status, ok: status < 300, headers: { get: () => null }, json } as unknown as Response);
}

const stalled = () => new Promise<never>(() => undefined);

beforeEach(() => jest.useFakeTimers());
afterEach(() => jest.useRealTimers());

it.each([200, 500])("times out as a network error when the body of a %i stalls", async (status) => {
  answerWith(status, stalled);

  const request = expect(send("GET", "/x", undefined, null)).rejects.toMatchObject({ status: 0 });
  await jest.advanceTimersByTimeAsync(15_000);

  await request;
});

it("gives an upload longer before giving up", async () => {
  answerWith(200, stalled);
  const settled = jest.fn();

  void send("POST", "/x", new FormData(), null).catch(settled);
  await jest.advanceTimersByTimeAsync(59_000);
  expect(settled).not.toHaveBeenCalled();
  await jest.advanceTimersByTimeAsync(1_000);

  expect(settled).toHaveBeenCalledWith(expect.objectContaining({ status: 0 }));
});

it("aborts a request whose headers never come", async () => {
  jest.spyOn(globalThis, "fetch").mockImplementation(
    (_input, init) =>
      new Promise((_resolve, reject) => init?.signal?.addEventListener("abort", () => reject(new Error("aborted")))),
  );

  const request = expect(send("GET", "/x", undefined, null)).rejects.toMatchObject({ status: 0 });
  await jest.advanceTimersByTimeAsync(15_000);

  await request;
});

it("keeps the status of an error whose body is not JSON, and leaves no timer behind", async () => {
  answerWith(502, () => Promise.reject(new SyntaxError("<html>")));

  await expect(send("GET", "/x", undefined, null)).rejects.toMatchObject({ status: 502, message: "HTTP 502" });

  expect(jest.getTimerCount()).toBe(0);
});
