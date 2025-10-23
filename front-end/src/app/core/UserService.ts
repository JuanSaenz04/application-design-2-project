import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserSignupDTO, CreationResponseDTO } from '../models/User';

@Injectable({
  providedIn: 'root'
})
export class AttractionService {
  private apiUrl = 'https://localhost:5154/users';

  constructor(private http: HttpClient) {}

  signUpUser(user: UserSignupDTO): Observable<CreationResponseDTO> {
    return this.http.post<CreationResponseDTO>(`${this.apiUrl}/signup`, user);
  }
}