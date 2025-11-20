import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MaintenanceCreatedResponseDTO, MaintenanceCreationDTO, MaintenanceDTO, MaintenanceStatusDTO } from '../models/maintenance.model';
import { environment } from '../../../../environments/environment';


@Injectable({
  providedIn: 'root'
})
export class MaintenanceService {
  private apiUrl = `${environment.apiUrl}/maintenances`;

  constructor(private http: HttpClient) {}

  createMaintenance(dto: MaintenanceCreationDTO): Observable<MaintenanceCreatedResponseDTO> {
    return this.http.post<MaintenanceCreatedResponseDTO>(this.apiUrl, dto);
  }

  getMaintenances(): Observable<MaintenanceDTO[]> {
    return this.http.get<MaintenanceDTO[]>(this.apiUrl);
  }

  getMaintenanceById(id: string): Observable<MaintenanceDTO> {
    return this.http.get<MaintenanceDTO>(`${this.apiUrl}/${id}`);
  }

  isAttractionUnderMaintenance(attractionId: string): Observable<MaintenanceStatusDTO> {
    return this.http.get<MaintenanceStatusDTO>(`${this.apiUrl}/under-maintenance`, { params: { attractionId } });
  }
}
