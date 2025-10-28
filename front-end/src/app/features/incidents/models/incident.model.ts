export interface IncidentSummaryDTO {
    id: string;
    reason: string;
    isActive: boolean;
    ActiveFrom?: Date;
    ActiveUntil?: Date;
}
