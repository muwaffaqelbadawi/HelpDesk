import { AuthStateService } from '@/core/auth/services/auth-state.service';
import { AuthService } from '@/core/auth/services/auth.service';
import { RedirectService } from '@/core/auth/services/redirect.service';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';

@Component({
  selector: 'app-logout',
  imports: [],
  template: ''
})
export class LogoutComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly authState = inject(AuthStateService);
  private readonly redirectService = inject(RedirectService);

  ngOnInit(): void {
    this.onSubmit();
  }

  onSubmit(): void {
    if (!this.authState.isAuthenticated()) {
      this.redirectService.redirect();
      return;
    }

    this.authService.logout().subscribe({
      next: () => {
        this.authState.clearSession();
        this.redirectService.redirect();
      },

      error: (error: unknown) => this.handleLogoutError(error),
    });
  }

  logoutError = signal<string | null>(null);

  private handleLogoutError(error: unknown): void {
    if (error instanceof HttpErrorResponse && error.status === 401) {
      this.logoutError.set('Logout failed.');
      return;
    }

    this.logoutError.set('An unexpected error occurred.');
  }
}
