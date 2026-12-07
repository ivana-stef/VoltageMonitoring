import type { BucketSize } from './ReadingsQuery'

export interface ReadingPoint {
  time: string
  avg: number
  min: number
  max: number
}

export interface ReadingSeries {
  assetId: number
  name: string
  points: ReadingPoint[]
}

export interface ReadingsResult {
  bucket: BucketSize
  from: string
  to: string
  series: ReadingSeries[]
}
