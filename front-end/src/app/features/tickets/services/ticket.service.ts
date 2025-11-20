import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreationResponseDTO, TicketCreationDTO, TicketDetailDTO, TicketSummaryDTO } from '../models/ticket.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TicketService {
  private apiUrl = `${environment.apiUrl}/tickets`;

  constructor(private http: HttpClient) {}

  buyTicket(ticket: TicketCreationDTO): Observable<CreationResponseDTO> {
    if (!ticket.eventId){
      return this.http.post<CreationResponseDTO>(`${this.apiUrl}`, ticket);
    }
    else{
      return this.http.post<CreationResponseDTO>(`${this.apiUrl}/special`, ticket);
    }
  }

  getTickets(): Observable<TicketSummaryDTO[]> {
    return this.http.get<TicketSummaryDTO[]>(this.apiUrl);
  }
  getTicketById(ticketId: string): Observable<TicketDetailDTO> {
    return this.http.get<TicketDetailDTO>(`${this.apiUrl}/${ticketId}`);
  }
}
