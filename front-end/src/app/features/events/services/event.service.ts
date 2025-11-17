import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  AttractionIdDTO,
  AttractionSummaryEventDTO,
  EventCreatedResponseDTO,
  EventCreationDTO,
  EventDetailDTO,
  EventSummaryDTO
} from '../models/event.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EventService {
  private apiUrl = `${environment.apiUrl}/events`;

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

  deleteEvent(eventId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${eventId}`);
  }

  getAttractions(eventId: string): Observable<AttractionSummaryEventDTO[]> {
    return this.http.get<AttractionSummaryEventDTO[]>(`${this.apiUrl}/${eventId}/attractions`);
  }

  deleteAttraction(eventId: string, attractionId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${eventId}/attractions/${attractionId}`);
  }

  addAttraction(eventId: string, dto: AttractionIdDTO): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${eventId}/attractions`, dto);
  }
}
