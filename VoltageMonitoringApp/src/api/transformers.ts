import type { PagedResult } from '../model/PagedResult'
import type { Transformer } from '../model/Transformer'

export async function getTransformers(page = 1, pageSize = 25, signal?: AbortSignal): Promise<PagedResult<Transformer>> {
  const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) })

  const response = await fetch(`/api/transformers?${params}`, { signal })

  if (!response.ok) {
    throw new Error(`Loading transformers failed (${response.status} ${response.statusText})`)
  }

  return (await response.json()) as PagedResult<Transformer>
}