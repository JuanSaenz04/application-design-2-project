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

