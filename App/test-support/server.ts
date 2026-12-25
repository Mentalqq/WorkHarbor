export type Call = { route: string; query: string; body: unknown; token: string | null };
export type Reply = { status: number; body?: unknown };
export type Route = Reply | ((call: Call) => Reply | Promise<Reply>);
export type Routes = Record<string, Route>;

export const ok = (body: unknown): Reply => ({ status: 200, body });
export const noContent: Reply = { status: 204 };
export const fail = (status: number, title = "Refused", errors?: Record<string, string[]>): Reply => ({
  status,
  body: { title, errors },
});
export const offline = (): Reply => {
  throw new TypeError("Network request failed");
};
export const page = <T>(items: T[], total = items.length, number = 1) =>
  ok({ items, page: number, pageSize: 20, total });

// Keys are "METHOD /path" without the query; a test may change `routes` as it goes.
export function serve(initial: Routes) {
  const routes: Routes = { ...initial };
  const calls: Call[] = [];

  jest.spyOn(globalThis, "fetch").mockImplementation(async (input, init) => {
    const [path = "", query = ""] = String(input).replace("http://api.test", "").split("?");
    const authorization = new Map(Object.entries(init?.headers ?? {})).get("Authorization");
    const call: Call = {
      route: `${init?.method ?? "GET"} ${path}`,
      query,
      body: typeof init?.body === "string" ? JSON.parse(init.body) : (init?.body ?? null),
      token: typeof authorization === "string" ? authorization.replace("Bearer ", "") : null,
    };
    calls.push(call);
    const route = routes[call.route] ?? fail(404, "Not found");
    const answer = typeof route === "function" ? await route(call) : route;
    return {
      status: answer.status,
      ok: answer.status >= 200 && answer.status < 300,
      headers: { get: () => null },
      json: async () => answer.body,
      blob: async () => new Blob(["image"]),
    } as unknown as Response;
  });

  return { routes, calls, to: (route: string) => calls.filter((call) => call.route === route) };
}
