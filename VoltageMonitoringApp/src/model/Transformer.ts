export interface Transformer {
    assetId: number;
    name: string;
    region: string | null;
    health: HealthStatus;
}

export type HealthStatus = 'Excellent' | 'Good' | 'Fair' | 'Poor' | 'Critical';