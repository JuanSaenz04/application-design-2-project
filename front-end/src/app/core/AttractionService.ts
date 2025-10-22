import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Attraction } from '../models/Attraction';

@Injectable({
  providedIn: 'root'
})
export class AttractionService {
  private apiUrl = 'https://your-api-url.com/attractions';

  constructor(private http: HttpClient) {}

  getAttractions(): Observable<Attraction[]> {
    return this.http.get<Attraction[]>(this.apiUrl);
  }

  getAttraction(id: string): Observable<Attraction> {
    return this.http.get<Attraction>(`${this.apiUrl}/${id}`);
  }

  createAttraction(attraction: Attraction): Observable<Attraction> {
    return this.http.post<Attraction>(this.apiUrl, attraction);
  }

  updateAttraction(id: string, attraction: Attraction): Observable<Attraction> {
    return this.http.put<Attraction>(`${this.apiUrl}/${id}`, attraction);
  }

  deleteAttraction(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}