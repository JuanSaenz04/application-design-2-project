export interface MaintenanceCreationDTO {
    attractionId: string;

    description: string;

    scheduledStart: string; 

    estimatedDuration: string;
}

export interface MaintenanceCreatedResponseDTO {
    maintenanceId: string;
}

export interface MaintenanceDTO {
    id: string;
    attractionId: string;
    description: string;
    scheduledStart: string; // ISO string
    scheduledEnd: string;   // ISO string
    estimatedDuration: string; // ISO or duration string
    incidentId?: string | null;
}

export interface MaintenanceStatusDTO {
    isUnderMaintenance: boolean;
    attractionId: string;
}
