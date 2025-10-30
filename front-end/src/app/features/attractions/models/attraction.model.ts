export interface AttractionSummary {
  attractionId: string;
  name: string;
  isActive: boolean;
}

export interface AttractionCreationDTO{
    Name: string;
    Capacity: number;
    Type: string;
    MinimumAge: number;
    IsActive: boolean;
}

export interface AttractionCreatedResponseDTO {
    AttractionId: string;
}

export interface AttractionDetailDTO {
    AttractionId: string;
    Name: string;
    Capacity: number;
    Type: string;
    MinimumAge: number;
    IsActive: boolean;
    HasActiveIncidents: boolean;
    HasActiveMaintenance: boolean;
}
