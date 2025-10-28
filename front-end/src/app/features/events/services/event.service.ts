import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { EventCreatedResponseDTO, EventCreationDTO, EventDetailDTO, EventSummaryDTO } from '../models/event.model';

@Injectable({
  providedIn: 'root'
})
export class EventService {
  private apiUrl = 'https://localhost:5154/events';

  constructor(private http: HttpClient) {}

  createEvent(dto: EventCreationDTO): Observable<EventCreatedResponseDTO> {
    return this.http.post<EventCreatedResponseDTO>(this.apiUrl, dto);
  }

  getEvents(): Observable<EventSummaryDTO[]> {
    return this.http.get<EventSummaryDTO[]>(this.apiUrl);
  }

  getEventById(eventId: string): Observable<EventDetailDTO> {
    return this.http.get<EventDetailDTO>(`${this.apiUrl}/${eventId}`);
  }
}
