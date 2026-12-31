import { AuthStateService } from '@/core/auth/services/auth-state.service';
import { AuthService } from '@/core/auth/services/auth.service';
import { RedirectService } from '@/core/auth/services/redirect.service';
import { Component, inject, OnInit } from '@angular/core';

@Component({
  selector: 'app-forgot-password',
  imports: [],
  template: ''
})
export class ForgotPasswordComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly authState = inject(AuthStateService);
  private readonly redirectService = inject(RedirectService);

  ngOnInit(): void {
    this.onSubmit();
  }

  onSubmit(): void {
    this.authService.forgotPassword().subscribe({
      next: () => {

        this.redirectService.redirect();
      },
    });
  }
}
