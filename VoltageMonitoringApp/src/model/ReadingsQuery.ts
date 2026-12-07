export const MAX_SELECTED_TRANSFORMERS = 10

export type BucketSize = 'Hour' | 'Day'

export interface ReadingsQuery {
  assetIds: number[]
  from: Date
  to: Date
  bucket: BucketSize
}
