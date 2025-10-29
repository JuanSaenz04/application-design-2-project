export interface IncidentSummaryDTO {
    id: string;
    reason: string;
    isActive: boolean;
}

export interface IncidentDetailDTO {
    id: string;
    reason: string;
    isActive: boolean;
    DateFrom?: Date;
    DateTo?: Date;
}
