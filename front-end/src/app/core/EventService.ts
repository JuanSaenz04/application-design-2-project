import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { EventCreationDTO, EventCreatedResponseDTO } from '../models/Event';

@Injectable({
  providedIn: 'root'
})
export class EventService {
  private apiUrl = 'https://localhost:4200/events';

  constructor(private http: HttpClient) {}

  createEvent(dto: EventCreationDTO): Observable<EventCreatedResponseDTO> {
    return this.http.post<EventCreatedResponseDTO>(this.apiUrl, dto);
  }
}
