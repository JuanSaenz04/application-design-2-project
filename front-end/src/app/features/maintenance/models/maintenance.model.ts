export interface MaintenanceCreationDTO {
    attractionId: string;

    description: string;

    scheduledStart: string; 

    estimatedDuration: string;
}

export interface MaintenanceCreatedResponseDTO {
    maintenanceId: string;
}
