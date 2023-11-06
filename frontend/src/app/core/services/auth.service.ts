import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, BehaviorSubject, tap } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface User {
  id: string;
  email: string;
  name: string;
  roles: string[];
  departmentId?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
  rememberMe?: boolean;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  user: User;
  expiresIn: number;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();
  
  // Angular 17 Signals
  isAuthenticated = signal(false);
  currentUser = signal<User | null>(null);

  constructor() {
    this.loadUserFromStorage();
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      `${environment.apiUrl}/api/v1/auth/login`,
      credentials
    ).pipe(
      tap(response => this.handleAuthResponse(response))
    );
  }

  loginWithAzureAd(): void {
    // Redirect to Azure AD OAuth2 login
    const params = new URLSearchParams({
      client_id: environment.azureAdClientId,
      response_type: 'code',
      redirect_uri: `${window.location.origin}/auth/callback`,
      response_mode: 'query',
      scope: 'openid profile email User.Read',
    });

    window.location.href = 
      `https://login.microsoftonline.com/${environment.azureAdTenantId}/oauth2/v2.0/authorize?${params}`;
  }

  logout(): void {
    localStorage.removeItem('access_token');
    localStorage.removeItem('refresh_token');
    localStorage.removeItem('user');
    
    this.currentUserSubject.next(null);
    this.isAuthenticated.set(false);
    this.currentUser.set(null);
    
    this.router.navigate(['/login']);
  }

  refreshToken(): Observable<LoginResponse> {
    const refreshToken = localStorage.getItem('refresh_token');
    
    return this.http.post<LoginResponse>(
      `${environment.apiUrl}/api/v1/auth/refresh`,
      { refreshToken }
    ).pipe(
      tap(response => this.handleAuthResponse(response))
    );
  }

  getToken(): string | null {
    return localStorage.getItem('access_token');
  }

  isTokenExpired(): boolean {
    const token = this.getToken();
    if (!token) return true;

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const expirationDate = new Date(payload.exp * 1000);
      return expirationDate < new Date();
    } catch {
      return true;
    }
  }

  hasRole(role: string): boolean {
    const user = this.currentUser();
    return user?.roles?.includes(role) ?? false;
  }

  hasAnyRole(roles: string[]): boolean {
    return roles.some(role => this.hasRole(role));
  }

  private handleAuthResponse(response: LoginResponse): void {
    localStorage.setItem('access_token', response.token);
    localStorage.setItem('refresh_token', response.refreshToken);
    localStorage.setItem('user', JSON.stringify(response.user));
    
    this.currentUserSubject.next(response.user);
    this.isAuthenticated.set(true);
    this.currentUser.set(response.user);
  }

  private loadUserFromStorage(): void {
    const userStr = localStorage.getItem('user');
    const token = this.getToken();
    
    if (userStr && token && !this.isTokenExpired()) {
      const user: User = JSON.parse(userStr);
      this.currentUserSubject.next(user);
      this.isAuthenticated.set(true);
      this.currentUser.set(user);
    }
  }
}
