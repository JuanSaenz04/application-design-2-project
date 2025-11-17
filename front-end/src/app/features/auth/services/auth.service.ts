import { DOCUMENT } from "@angular/common";
import { HttpClient } from "@angular/common/http";
import { inject, Injectable, signal } from "@angular/core";
import { LoginRequestDTO, LoginResponseDTO } from "../models/auth.model";
import { tap } from "rxjs";
import { UserDetailDTO } from "../../users/models/user.model";
import { environment } from "../../../../environments/environment";

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private apiUrl = `${environment.apiUrl}/login`;
    private http = inject(HttpClient);
    private document = inject(DOCUMENT);
    private localStorage = this.document.defaultView?.localStorage;
    
    currentUserRoles = signal<string[] | null>(null);

    constructor() {
        if (this.isLoggedIn()) {
            this.loadUserProfile();
        }
    }

    login(email: string, password: string) {
        var dto: LoginRequestDTO = {
            email,
            password
        };
        return this.http.post<LoginResponseDTO>(this.apiUrl, dto).pipe(
            tap(response => {
                this.saveToken(response.token);
                this.loadUserProfile();
            })
        );
    }

    loadUserProfile(): void {
        this.http.get<UserDetailDTO>(`${environment.apiUrl}/users/profile`).subscribe(user => {
            this.currentUserRoles.set(user.roles.map(role => role.name));
        });
    }

    private saveToken(token: string): void {
        if (this.localStorage) {
            this.localStorage.setItem('token', token);
        }
    }

    getToken(): string | null {
        if (this.localStorage) {
            return this.localStorage.getItem('token');
        }
        return null;
    }

    logout(): void {
        if (this.localStorage) {
            this.localStorage.removeItem('token');
        }
        this.currentUserRoles.set(null);
    }

    isLoggedIn(): boolean {
        return !!this.getToken();
    }

    hasRole(role: string): boolean {
        return this.currentUserRoles()?.some(r => r === role) ?? false;
    }
}