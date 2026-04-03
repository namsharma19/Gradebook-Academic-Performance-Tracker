import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

export interface User {
  id: number;
  email: string;
  name: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  // Using signals for reactive state
  currentUser = signal<User | null>(null);
  
  private apiUrl = '/api/auth';

  constructor(private http: HttpClient, private router: Router) {
    this.checkSession();
  }

  get token(): string | null {
    return localStorage.getItem('token');
  }

  isAuthenticated(): boolean {
    return !!this.token;
  }

  hasRole(role: string): boolean {
    return this.currentUser()?.role === role;
  }

  login(credentials: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, credentials).pipe(
      tap(res => {
        if (res && res.token) {
          localStorage.setItem('token', res.token);
          this.checkSession();
          this.router.navigate(['/dashboard']);
        }
      })
    );
  }

  register(userData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/register`, userData);
  }

  logout() {
    localStorage.removeItem('token');
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  private checkSession() {
    const token = this.token;
    if (token && token.split('.').length === 3) {
      try {
        // Decode JWT payload (simple robust approach)
        const parts = token.split('.');
        const payload = JSON.parse(atob(parts[1].replace(/-/g, '+').replace(/_/g, '/')));
        this.currentUser.set({
          id: parseInt(payload.sub || payload.nameid, 10), // nameid is typical in .NET Core
          email: payload.email,
          name: payload.name,
          role: payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
        });
      } catch (e) {
        console.error('Session check failed', e);
        this.logout();
      }
    } else {
      this.currentUser.set(null);
    }
  }
}
