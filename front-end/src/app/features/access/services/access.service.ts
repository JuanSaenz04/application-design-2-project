import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { AttractionReportDTO } from '../models/report.model';
import { GetVisitsDTO, VisitCreatedDTO, VisitCreationDTO, VisitDTO } from '../models/access.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AccessService {
  private apiUrl = `${environment.apiUrl}/access`;

  constructor(private http: HttpClient) {}

  getAttractionsVisitsBetweenDates(startDate: string, endDate: string): Observable<AttractionReportDTO[]> {
    const params = new HttpParams()
      .set('startDate', startDate)
      .set('endDate', endDate);
    return this.http.get<AttractionReportDTO[]>(`${this.apiUrl}/visits`, { params });
  }

  enterAttraction(attractionId: string, ticketId: string): Observable<VisitCreatedDTO> {
    var dto: VisitCreationDTO = {
        attractionId,
        ticketId
    };

    return this.http.post<VisitCreatedDTO>(this.apiUrl, dto);
  }

  getUnexitedVisits(): Observable<VisitDTO[]> {
    return this.http.get<GetVisitsDTO>(`${this.apiUrl}/visits/unexited`)
        .pipe(map(response => response.visits));
  }

  exitAttraction(visitId: string): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${visitId}`, {});
  }
}

