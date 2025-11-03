export interface VisitCreationDTO {
    attractionId: string;
    ticketId: string;
}

export interface VisitCreatedDTO {
    visitId: string;
}

export interface VisitDTO {
    visitId: string;
    entryTime: string;
    attractionName: string;
    userEmail: string;
}

export interface GetVisitsDTO {
    visits: VisitDTO[];
}