import { MAX_SELECTED_TRANSFORMERS, type BucketSize } from "./model/ReadingsQuery"

export interface ChartState {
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

export function readUrlState(defaultState: ChartState): ChartState {
    const params = new URLSearchParams(window.location.search)

    const ids = [...new Set(params.getAll('ids').map(Number))]
        .filter(id => Number.isInteger(id) && id > 0)
        .slice(0, MAX_SELECTED_TRANSFORMERS)

    const from = parseDay(params.get('from'))
    const to = parseDay(params.get('to'))
    const bucket = params.get('bucket')

    return {
        ids: params.has('ids') ? ids : defaultState.ids,
        days: from && to && from <= to ? [from, to] : defaultState.days,
        bucket: bucket === 'Hour' || bucket === 'Day' ? bucket : defaultState.bucket,
    }
}

export function writeUrlState(state: ChartState) {
    const params = new URLSearchParams()
    for (const id of state.ids) params.append('ids', String(id))
    params.set('from', toDayText(state.days[0]))
    params.set('to', toDayText(state.days[1]))
    params.set('bucket', state.bucket)

    history.replaceState(null, '', `?${params}`)
}