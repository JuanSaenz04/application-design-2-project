import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreationResponseDTO, TicketCreationDTO } from '../models/Ticket';

@Injectable({
  providedIn: 'root'
})
export class TicketService {
  private apiUrl = 'http://localhost:5154/tickets';

  constructor(private http: HttpClient) {}

  buyTicket(ticket: TicketCreationDTO): Observable<CreationResponseDTO> {
    if (!ticket.eventId){
      return this.http.post<CreationResponseDTO>(`${this.apiUrl}`, ticket);
    }
    else{
      return this.http.post<CreationResponseDTO>(`${this.apiUrl}/special`, ticket);
    }
  }
}
