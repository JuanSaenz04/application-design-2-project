export interface CreationResponseDTO {
  ticketId: string;
}

export interface TicketCreationDTO {
  visitDate: Date;
  eventId?: string;
}

export interface TicketSummaryDTO {
  visitDate: Date;
  ticketId?: string;
  eventId?: string;
}

export interface TicketDetailDTO {
  ticketId: string;
  ownerId: string;
  visitDate: Date;
  type: string;
  eventId?: string;
}

export interface TicketCreatedResponseDTO {
  ticketId: string;
}
