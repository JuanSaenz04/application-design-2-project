export interface EventCreationDTO {
  name: string;
  date: Date;
  time: string;
  capacity: number;
  additionalCost: number;
}

export interface EventCreatedResponseDTO {
  eventId: string;
}

export interface EventSummaryDTO {
  eventId: string;
  name: string;
}
