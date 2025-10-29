import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IncidentDetailDTO, IncidentSummaryDTO } from '../models/incident.model';

@Injectable({
  providedIn: 'root'
})
export class IncidentService {
  private apiUrl = 'https://localhost:5154/incidents';

  constructor(private http: HttpClient) {}

  getIncidents(): Observable<IncidentSummaryDTO[]> {
      return this.http.get<IncidentSummaryDTO[]>(this.apiUrl);
    }

  getIncidentById(id: string): Observable<IncidentDetailDTO> {
    const url = `${this.apiUrl}/${id}`;
    return this.http.get<IncidentDetailDTO>(url);
  }
}
