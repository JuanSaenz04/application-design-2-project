import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MaintenanceCreatedResponseDTO, MaintenanceCreationDTO } from '../models/maintenance.model';


@Injectable({
  providedIn: 'root'
})
export class MaintenanceService {
  private apiUrl = 'http://localhost:5154/maintenances';

  constructor(private http: HttpClient) {}

  createMaintenance(dto: MaintenanceCreationDTO): Observable<MaintenanceCreatedResponseDTO> {
    return this.http.post<MaintenanceCreatedResponseDTO>(this.apiUrl, dto);
  }
}
