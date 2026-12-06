import type { HealthStatus } from "./Transformer"

export type SortBy = 'name' | 'region' | 'health'
export type SortDirection = 'asc' | 'desc'

export interface TransformerQuery {
  page: number
  pageSize: number
  sortBy: SortBy
  sortDir: SortDirection
  region?: string
  health?: HealthStatus
}