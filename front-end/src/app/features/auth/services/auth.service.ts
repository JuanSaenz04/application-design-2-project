import { DOCUMENT } from "@angular/common";
import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { LoginRequestDTO, LoginResponseDTO } from "../models/auth.model";
import { tap } from "rxjs";

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private apiUrl = 'http://localhost:5154/login';
    private http = inject(HttpClient);
    private document = inject(DOCUMENT);
    private localStorage = this.document.defaultView?.localStorage;

    login(email: string, password: string) {
        var dto: LoginRequestDTO = {
            email,
            password
        };
        return this.http.post<LoginResponseDTO>(this.apiUrl, dto).pipe(
            tap(response => this.saveToken(response.token))
        );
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
    }

    isLoggedIn(): boolean {
        return !!this.getToken();
    }
}