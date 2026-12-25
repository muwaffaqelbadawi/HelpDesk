import { HttpErrorResponse } from '@angular/common/http';
import { computed, Injectable, signal } from '@angular/core';
import { catchError, finalize, map, Observable, of, shareReplay, tap, throwError } from 'rxjs';
import { AuthSession } from '../user-session/auth-session';
import { AuthUserData } from './auth-user-data';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root',
})

export class AuthStateService {
  private readonly _session = signal<AuthSession | null>(null);
  private readonly _backendUnavailable = signal(false);
  private readonly _hydrated = signal(false);
  private initialization$: Observable<void> | null = null;
  readonly session = this._session.asReadonly();
  readonly isAuthenticated = computed(() => this._session() !== null);
  readonly backendUnavailable = this._backendUnavailable.asReadonly();
  readonly isHydrated = this._hydrated.asReadonly();

  private loadSession(authService: AuthService): Observable<void> {
    return authService.getAuthenticatedUser().pipe(
      tap((response) => {
        const authUserData = response.data?.authUserData;

        if (this.isValidAuthUserData(authUserData)) {
          this.setSession(authUserData);
        } else {
          this.clearSession();
        }

        console.log('Auth user data:', authUserData);
        console.log('Validation result:', this.isValidAuthUserData(authUserData));
      }),

      map(() => undefined),
      catchError((error: HttpErrorResponse) => {
        if (error.status === 0) {
          this.setBackendUnavailable();
        } else {
          this.clearSession();
        }

        return throwError(() => error);
      }),
      finalize(() => {
        this._hydrated.set(true);
      }),
    );
  }

  private isValidAuthUserData(value: unknown): value is AuthUserData {
    if (!value || typeof value !== 'object') {
      return false;
    }

    const user = value as Record<string, unknown>;

    return (
      typeof user['mustResetPassword'] === 'boolean' &&
      Array.isArray(user['roles']) &&
      user['roles'].every((role) => typeof role === 'string')
    );
  }

  initialize(authService: AuthService): Observable<void> {
    if (this._hydrated()) {
      return of(undefined);
    }

    if (!this.initialization$) {
      this.initialization$ = this.loadSession(authService).pipe(
        catchError(() => of(undefined)),
        finalize(() => {
          this.initialization$ = null;
        }),
        shareReplay({ bufferSize: 1, refCount: false }),
      );
    }

    return this.initialization$;
  }

  refreshSession(authService: AuthService): Observable<void> {
    return this.loadSession(authService);
  }

  setSession(authUserData: AuthUserData): void {
    this._session.set({
      authUserData,
    });

    this._backendUnavailable.set(false);
    this._hydrated.set(true);
  }

  setBackendUnavailable(): void {
    this._backendUnavailable.set(true);
  }

  clearSession(): void {
    this._session.set(null);
    this._hydrated.set(true);
  }
}
