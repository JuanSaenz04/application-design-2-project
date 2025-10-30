export interface MaintenanceCreationDTO {
    attractionId: string;

    description: string;

    scheduledStart: string; // ISO or datetime-local string

    estimatedDuration: string;
}

export interface MaintenanceCreatedResponseDTO {
    maintenanceId: string;
}
