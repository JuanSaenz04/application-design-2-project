export interface IncidentSummaryDTO {
    incidentId: string;
    reason: string;
    isActive: boolean;
}

export interface IncidentDetailDTO {
    incidentId: string;
    reason: string;
    isActive: boolean;
    activeFrom?: Date;
    activeUntil?: Date;
}
