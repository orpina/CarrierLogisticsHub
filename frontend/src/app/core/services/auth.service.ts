import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap, catchError, throwError } from 'rxjs';
import { ApiService } from './api.service';
import { AuthStore } from '@core/stores/auth.store';
import { LoginRequest, LoginResponse, User } from '@core/models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly api = inject(ApiService);
  private readonly authStore = inject(AuthStore);
  private readonly router = inject(Router);

  login(credentials: LoginRequest): Observable<LoginResponse> {
    this.authStore.setLoading(true);
    this.authStore.setError(null);

    return this.api.post<LoginResponse>('auth/login', credentials).pipe(
      tap(response => {
        const user: User = {
          username: response.username,
          fullName: response.fullName,
          token: response.token
        };
        this.authStore.setUser(user);
        this.authStore.setLoading(false);
      }),
      catchError(error => {
        this.authStore.setError(error.message || 'Login failed');
        this.authStore.setLoading(false);
        return throwError(() => error);
      })
    );
  }

  logout(): void {
    this.authStore.clear();
    this.router.navigate(['/auth/login']);
  }

  initializeAuth(): void {
    this.authStore.loadUserFromStorage();
  }

  getToken(): string | null {
    const user = this.authStore.user();
    return user?.token || null;
  }
}
