import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AttractionCreationDTO, AttractionDetailDTO, AttractionSummary } from '../models/attraction.model';
import { IncidentCreationDTO, IncidentCreationResponseDTO } from '../models/incident.model';
import { IncidentSummaryDTO } from '../../incidents/models/incident.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AttractionService {
  private apiUrl = `${environment.apiUrl}/attractions`;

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
  
  getIncidentsOfAttraction(id: string): Observable<IncidentSummaryDTO[]> {
    return this.http.get<IncidentSummaryDTO[]>(`${this.apiUrl}/${id}/incidents`);
  }
  addIncidentToAttraction(incident: IncidentCreationDTO): Observable<IncidentCreationResponseDTO> {
    return this.http.post<IncidentCreationResponseDTO>(`${this.apiUrl}/${incident.attractionId}/incidents`, incident);
  }
  deleteAttraction(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  updateAttraction(id: string, dto: AttractionCreationDTO): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, dto);
  }
}
