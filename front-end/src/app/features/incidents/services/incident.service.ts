import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IncidentDetailDTO, IncidentSummaryDTO } from '../models/incident.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class IncidentService {
  private apiUrl = `${environment.apiUrl}/incidents`;

  constructor(private http: HttpClient) {}

  getIncidents(): Observable<IncidentSummaryDTO[]> {
      return this.http.get<IncidentSummaryDTO[]>(this.apiUrl);
    }

  getIncidentById(id: string): Observable<IncidentDetailDTO> {
    const url = `${this.apiUrl}/${id}`;
    return this.http.get<IncidentDetailDTO>(url);
  }

  deleteIncident(id: string): Observable<void> {
    const url = `${this.apiUrl}/${id}`;
    return this.http.delete<void>(url);
  }

  updateIncident(id: string, dto: IncidentDetailDTO): Observable<void> {
    const url = `${this.apiUrl}/${id}`;
    return this.http.put<void>(url, dto);
  }
}
