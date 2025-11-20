import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserSignupDTO, CreationResponseDTO, UserSummaryDTO, UserDetailDTO, UserCreationDTO, UserModificationDTO } from '../models/user.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private apiUrl = `${environment.apiUrl}/users`;

  constructor(private http: HttpClient) {}

  signUpUser(user: UserSignupDTO): Observable<CreationResponseDTO> {
    return this.http.post<CreationResponseDTO>(`${this.apiUrl}/signup`, user);
  }

  getUsersSummary(): Observable<UserSummaryDTO[]> {
    return this.http.get<UserSummaryDTO[]>(this.apiUrl);
  }

  getUserById(userId: string): Observable<UserDetailDTO> {
    return this.http.get<UserDetailDTO>(`${this.apiUrl}/${userId}`);
  }

  getUserProfile(): Observable<UserDetailDTO> {
    return this.http.get<UserDetailDTO>(`${this.apiUrl}/profile`);
  }

  updateUserProfile(user: UserModificationDTO): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/profile`, user);
  }

  createUser(user: UserCreationDTO): Observable<CreationResponseDTO> {
    return this.http.post<CreationResponseDTO>(`${this.apiUrl}`, user);
  }
}