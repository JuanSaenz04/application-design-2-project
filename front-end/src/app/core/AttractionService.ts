import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AttractionSummary } from '../models/Attraction';
import { AttractionCreationDTO } from '../models/Attraction';
import { AttractionDetailDTO } from '../models/Attraction';
import { IncidentCreationDTO, IncidentCreationResponseDTO } from '../models/Incident';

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
    return this.http.post<IncidentCreationResponseDTO>(`${this.apiUrl}/${incident.AttractionId}/incidents`, incident);
  }
}
