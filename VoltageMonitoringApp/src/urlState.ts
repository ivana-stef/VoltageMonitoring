import { MAX_SELECTED_TRANSFORMERS, type BucketSize } from "./model/ReadingsQuery"
import { HEALTH_STATUSES, type HealthStatus } from "./model/Transformer"
import type { TransformerFilters } from "./model/TransformerQuery"

const MAX_FILTER_LENGTH = 100

export interface UrlState {
    filters: TransformerFilters
    ids: number[]
    days: [Date, Date]
    bucket: BucketSize
}

function toDayText(day: Date): string {
    const month = String(day.getMonth() + 1).padStart(2, '0')
    const date = String(day.getDate()).padStart(2, '0')
    return `${day.getFullYear()}-${month}-${date}`
}

function parseDay(text: string | null): Date | null {
    if (!text) return null
    const [year, month, date] = text.split('-').map(Number)
    const day = new Date(year!, month! - 1, date)
    return toDayText(day) === text ? day : null
}

function parseText(text: string | null): string | undefined {
    const value = text?.trim()
    return value && value.length <= MAX_FILTER_LENGTH ? value : undefined
}

function parseHealth(text: string | null): HealthStatus | undefined {
    return HEALTH_STATUSES.find(h => h === text)
}

export function readUrlState(defaultState: UrlState): UrlState {
    const params = new URLSearchParams(window.location.search)

    const ids = [...new Set(params.getAll('ids').map(Number))]
        .filter(id => Number.isInteger(id) && id > 0)
        .slice(0, MAX_SELECTED_TRANSFORMERS)

    const from = parseDay(params.get('from'))
    const to = parseDay(params.get('to'))
    const bucket = params.get('bucket')

    return {
        filters: {
            search: parseText(params.get('search')),
            region: parseText(params.get('region')),
            health: parseHealth(params.get('health')),
        },
        ids: params.has('ids') ? ids : defaultState.ids,
        days: from && to && from <= to ? [from, to] : defaultState.days,
        bucket: bucket === 'Hour' || bucket === 'Day' ? bucket : defaultState.bucket,
    }
}

export function writeUrlState(state: UrlState) {
    const params = new URLSearchParams()
    if (state.filters.search) params.set('search', state.filters.search)
    if (state.filters.region) params.set('region', state.filters.region)
    if (state.filters.health) params.set('health', state.filters.health)
    for (const id of state.ids) params.append('ids', String(id))
    params.set('from', toDayText(state.days[0]))
    params.set('to', toDayText(state.days[1]))
    params.set('bucket', state.bucket)

    history.replaceState(null, '', `?${params}`)
}
