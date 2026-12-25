import { apiUrl, ConfigError } from "./config";

const REQUEST_TIMEOUT_MS = 15_000;
const UPLOAD_TIMEOUT_MS = 60_000;

export class ApiError extends Error {
  status: number;
  errors: Record<string, string[]>;
  retryAfterSeconds: number | null;

  constructor(
    status: number,
    title: string | null,
    errors: Record<string, string[]>,
    retryAfterSeconds: number | null = null,
  ) {
    super(title ?? `HTTP ${status}`);
    this.status = status;
    this.errors = errors;
    this.retryAfterSeconds = retryAfterSeconds;
  }

  get isNetwork(): boolean {
    return this.status === 0;
  }
}

function parseRetryAfterSeconds(header: string | null): number | null {
  if (!header) return null;
  const seconds = Number(header);
  return Number.isFinite(seconds) && seconds >= 0 ? seconds : null;
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null;
}

function parseProblem(body: unknown): { title: string | null; errors: Record<string, string[]> } {
  if (!isRecord(body)) return { title: null, errors: {} };

  const errors: Record<string, string[]> = {};
  if (isRecord(body.errors)) {
    for (const [field, messages] of Object.entries(body.errors)) {
      if (Array.isArray(messages)) errors[field] = messages.filter((m): m is string => typeof m === "string");
    }
  }

  return { title: typeof body.title === "string" ? body.title : null, errors };
}

// Not left to fetch: a native body read is not guaranteed to reject when its request is aborted.
function untilAborted<T>(work: Promise<T>, signal: AbortSignal): Promise<T> {
  return new Promise((resolve, reject) => {
    const abort = () => reject(new Error("Aborted"));
    if (signal.aborted) abort();
    else signal.addEventListener("abort", abort);
    work.then(resolve, reject).finally(() => signal.removeEventListener("abort", abort));
  });
}

// `null` for a body that is not JSON.
async function readBody(response: Response, signal: AbortSignal): Promise<unknown> {
  try {
    return await untilAborted<unknown>(response.json(), signal);
  } catch (error) {
    if (signal.aborted) throw error;
    return null;
  }
}

export async function send<T>(method: string, path: string, body: unknown, accessToken: string | null): Promise<T> {
  if (!apiUrl) throw new ConfigError("EXPO_PUBLIC_API_URL is not set. Copy .env.example to .env and set it.");

  // fetch must write the multipart Content-Type itself: only it knows the boundary.
  const multipart = body instanceof FormData;
  const controller = new AbortController();
  const timer = setTimeout(() => controller.abort(), multipart ? UPLOAD_TIMEOUT_MS : REQUEST_TIMEOUT_MS);

  let response: Response;
  let payload: unknown;
  try {
    response = await fetch(`${apiUrl}${path}`, {
      method,
      signal: controller.signal,
      headers: {
        Accept: "application/json",
        ...(body === undefined || multipart ? {} : { "Content-Type": "application/json" }),
        ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
      },
      body: body === undefined ? undefined : multipart ? body : JSON.stringify(body),
    });
    if (response.status !== 204) payload = await readBody(response, controller.signal);
  } catch {
    throw new ApiError(0, "Network request failed", {});
  } finally {
    clearTimeout(timer);
  }

  if (!response.ok) {
    const problem = parseProblem(payload);
    const retryAfterSeconds =
      response.status === 429 ? parseRetryAfterSeconds(response.headers.get("Retry-After")) : null;
    throw new ApiError(response.status, problem.title, problem.errors, retryAfterSeconds);
  }

  return payload as T;
}
