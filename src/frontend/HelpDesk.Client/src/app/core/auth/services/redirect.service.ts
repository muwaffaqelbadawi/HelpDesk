import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { AuthStateService } from './auth-state.service';

@Injectable({
  providedIn: 'root',
})
export class RedirectService {
  private readonly authState = inject(AuthStateService);
  private readonly router = inject(Router);

  redirect(): void {
    const authenticatedUser = this.authState.session()?.authUserData;

    if (!authenticatedUser) {
      this.router.navigate(['/auth/login']);
      return;
    }

    if (authenticatedUser == null) {
      this.router.navigate(['/auth/login']);
      return;
    }

    if (authenticatedUser.mustResetPassword) {
      this.router.navigate(['/auth/change-password']);
      return;
    }

    if (authenticatedUser.roles.includes('SuperAdmin') || authenticatedUser.roles.includes('Admin')) {
      this.router.navigate(['/dashboard']);
      return;
    }

    if (authenticatedUser.roles.includes('Agent') || authenticatedUser.roles.includes('Support')) {
      this.router.navigate(['/home']);
    }
  }
}
