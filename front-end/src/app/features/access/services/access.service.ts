import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AttractionReportDTO } from '../models/report.model';
import { VisitCreatedDTO, VisitCreationDTO } from '../models/access.model';

@Injectable({ providedIn: 'root' })
export class AccessService {
  private apiUrl = 'http://localhost:5154/access';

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
}

