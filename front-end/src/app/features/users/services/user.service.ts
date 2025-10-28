import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserSignupDTO, CreationResponseDTO, UserSummaryDTO, UserDetailDTO, UserCreationDTO, UserModificationDTO } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private apiUrl = 'http://localhost:5154/users';

  constructor(private http: HttpClient) {}

  signUpUser(user: UserSignupDTO): Observable<CreationResponseDTO> {
    return this.http.post<CreationResponseDTO>(`${this.apiUrl}/signup`, user);
  }

  getUsersSummary(): Observable<UserSummaryDTO[]> {
    return this.http.get<UserSummaryDTO[]>(`${this.apiUrl}/users`);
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