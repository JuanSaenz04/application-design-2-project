export interface AttractionSummary {
  AttractionId: string;
  Name: string;
  Capacity: number;
  Type: string;
  MinimumAge: number;
  IsActive: boolean;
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
