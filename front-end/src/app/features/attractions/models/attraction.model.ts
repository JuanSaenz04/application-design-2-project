export interface AttractionSummary {
  attractionId: string;
  name: string;
  isActive: boolean;
}

export interface AttractionCreationDTO{
    name: string;
    capacity: number;
    type: string;
    minimumAge: number;
    isActive: boolean;
}

export interface AttractionCreatedResponseDTO {
    attractionId: string;
}

export interface AttractionDetailDTO {
    attractionId: string;
    name: string;
    capacity: number;
    remainingCapacity: number;
    type: string;
    minimumAge: number;
    isActive: boolean;
    hasActiveIncidents: boolean;
    hasActiveMaintenance: boolean;
}
