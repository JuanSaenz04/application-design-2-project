import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AttractionCreationDTO, AttractionDetailDTO, AttractionSummary } from '../models/attraction.model';
import { IncidentCreationDTO, IncidentCreationResponseDTO } from '../models/incident.model';

@Injectable({ providedIn: 'root' })
export class AttractionService {
  private apiUrl = 'http://localhost:5154/attractions';

  constructor(private http: HttpClient) {}

  getAttractions(): Observable<AttractionSummary[]> {
    return this.http.get<AttractionSummary[]>(this.apiUrl);
  }

  addAttraction(attraction: AttractionCreationDTO): Observable<AttractionCreationDTO> {
    return this.http.post<AttractionCreationDTO>(this.apiUrl, attraction);
  }

  getAttractionById(id: string): Observable<AttractionDetailDTO> {
    return this.http.get<AttractionDetailDTO>(`${this.apiUrl}/${id}`);
  }
  addIncidentToAttraction(incident: IncidentCreationDTO): Observable<IncidentCreationResponseDTO> {
    return this.http.post<IncidentCreationResponseDTO>(`${this.apiUrl}/${incident.attractionId}/incidents`, incident);
  }
  deleteAttraction(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
