import { useCallback, useState } from "react";
import { pageCount, type Page } from "../lib/paging";
import { useResource } from "./use-resource";

// `source` must be referentially stable; a new one goes back to page 1.
export function usePagedList<T>(source: (page: number) => Promise<Page<T>>) {
  const [paging, setPaging] = useState({ source: () => source, page: 1 });
  const page = paging.source() === source ? paging.page : 1;
  const load = useCallback(() => source(page), [source, page]);
  const resource = useResource(load);
  const pages = resource.state.status === "ready" ? pageCount(resource.state.data) : null;
  const setPage = (next: number) => setPaging({ source: () => source, page: next });

  // The list shrank under the current page.
  if (pages !== null && page > pages) setPage(pages);

  return { ...resource, page, pages, setPage };
}
