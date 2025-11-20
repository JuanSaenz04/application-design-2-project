export interface IncidentCreationDTO {
    attractionId: string;
    reason: string;
    isActive: boolean;
}

export interface IncidentCreationResponseDTO {
    incidentId: string;
}