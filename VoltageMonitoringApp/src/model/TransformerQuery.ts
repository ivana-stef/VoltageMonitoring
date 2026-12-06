import type { HealthStatus } from "./Transformer"

export type SortBy = 'name' | 'region' | 'health'
export type SortDirection = 'asc' | 'desc'

export interface TransformerFilters {
  search?: string
  region?: string
  health?: HealthStatus
}

export interface TransformerQuery extends TransformerFilters {
  page: number
  pageSize: number
  sortBy: SortBy
  sortDir: SortDirection
}
