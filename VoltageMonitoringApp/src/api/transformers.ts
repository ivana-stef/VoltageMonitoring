import type { TransformerQuery } from '@/model/TransformerQuery'
import type { PagedResult } from '../model/PagedResult'
import type { Transformer } from '../model/Transformer'
import { errorMessage } from './http'

export async function getTransformers(query: TransformerQuery, signal?: AbortSignal): Promise<PagedResult<Transformer>> {
    const params = new URLSearchParams({
        page: String(query.page),
        pageSize: String(query.pageSize),
        sortBy: query.sortBy,
        sortDir: query.sortDir,
    })

    if (query.search) params.set('search', query.search)
    if (query.region) params.set('region', query.region)
    if (query.health) params.set('health', query.health)

    const response = await fetch(`/api/transformers?${params}`, { signal })

    if (!response.ok) {
        throw new Error(await errorMessage(response, 'Loading transformers failed'))
    }

    return (await response.json()) as PagedResult<Transformer>
}

export async function getRegions(signal?: AbortSignal): Promise<string[]> {
    const response = await fetch('/api/transformers/regions', { signal })

    if (!response.ok) {
        throw new Error(await errorMessage(response, 'Loading regions failed'))
    }

    return (await response.json()) as string[]
}