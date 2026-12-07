import { errorMessage } from './http'
import type { ReadingsResult } from '@/model/Readings'
import type { ReadingsQuery } from '@/model/ReadingsQuery'

export async function getReadings(query: ReadingsQuery, signal?: AbortSignal): Promise<ReadingsResult> {
  const params = new URLSearchParams({
    from: query.from.toISOString(),
    to: query.to.toISOString(),
    bucket: query.bucket,
  })
  for (const id of query.assetIds) params.append('assetIds', String(id))

  const response = await fetch(`/api/readings?${params}`, { signal })

  if (!response.ok) {
    throw new Error(await errorMessage(response, 'Loading readings failed'))
  }

  return (await response.json()) as ReadingsResult
}
