// src/app/services/auth.service.ts
import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap, catchError, of, map, Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = `${environment.apiUrl}/auth`;
  isAuthenticated = signal<boolean>(false);

  constructor(private http: HttpClient) {}

  login(credentials: { email: string; password: string }) {
    return this.http.post(`${this.apiUrl}/login`, credentials).pipe(
      tap(() => this.isAuthenticated.set(true))
    );
  }

  checkSession(): Observable<boolean> {
    return this.http.get<{ authenticated: boolean }>(`${this.apiUrl}/check`).pipe(
      map(res => {
        this.isAuthenticated.set(res.authenticated);
        return res.authenticated;
      }),
      catchError(() => {
        this.isAuthenticated.set(false);
        return of(false);
      })
    );
  }

  logout() {
    return this.http.post(`${this.apiUrl}/logout`, {}).pipe(
      tap(() => this.clearLocalState())
    );
  }

  clearLocalState() {
    this.isAuthenticated.set(false);
  }
}
