import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AttractionSummary } from '../models/Attraction';

@Injectable({ providedIn: 'root' })
export class AttractionService {
  private apiUrl = 'http://localhost:5154/attractions';

  constructor(private http: HttpClient) {}

  getAttractions(): Observable<AttractionSummary[]> {
    return this.http.get<AttractionSummary[]>(this.apiUrl);
  }
}
