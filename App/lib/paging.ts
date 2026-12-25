export type Page<T> = { items: T[]; page: number; pageSize: number; total: number };

export const PAGE_SIZE = 20;

export function pageCount(page: Page<unknown>): number {
  return Math.max(1, Math.ceil(page.total / page.pageSize));
}
