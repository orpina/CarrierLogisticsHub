import { Injectable, signal, computed } from '@angular/core';
import { User } from '@core/models';

@Injectable({
  providedIn: 'root'
})
export class AuthStore {
  private readonly _user = signal<User | null>(null);
  private readonly _loading = signal<boolean>(false);
  private readonly _error = signal<string | null>(null);

  readonly user = this._user.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly error = this._error.asReadonly();
  readonly isAuthenticated = computed(() => this._user() !== null);

  setUser(user: User | null): void {
    this._user.set(user);
    if (user) {
      localStorage.setItem('user', JSON.stringify(user));
    } else {
      localStorage.removeItem('user');
    }
  }

  setLoading(loading: boolean): void {
    this._loading.set(loading);
  }

  setError(error: string | null): void {
    this._error.set(error);
  }

  loadUserFromStorage(): void {
    const userJson = localStorage.getItem('user');
    if (userJson) {
      try {
        const user = JSON.parse(userJson) as User;
        this._user.set(user);
      } catch {
        localStorage.removeItem('user');
      }
    }
  }

  clear(): void {
    this._user.set(null);
    this._error.set(null);
    localStorage.removeItem('user');
  }
}
