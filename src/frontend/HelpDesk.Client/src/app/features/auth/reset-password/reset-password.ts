import { Component, inject } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TranslatePipe } from '@ngx-translate/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { PasswordModule } from 'primeng/password';
import { InputPasswordModule } from 'primeng/inputpassword';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
import { InputTextModule } from 'primeng/inputtext';
import { AuthService } from '../../../core/auth/services/auth.service';
import { AuthStateService } from '../../../core/auth/services/auth-state.service';
import { ActivatedRoute } from '@angular/router';
import { passwordValidators } from '../../../shared/validators/password.validators';
import { RedirectService } from '@/core/auth/services/redirect.service';

@Component({
  selector: 'app-reset-password',
  imports:
    [
      CardModule,
      PasswordModule,
      ReactiveFormsModule,
      ButtonModule,
      TranslatePipe,
      InputPasswordModule,
      IconFieldModule,
      InputIconModule,
      InputTextModule
    ],
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.css',
})
export class ResetPasswordComponent {
  private fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly authState = inject(AuthStateService);
  private readonly route = inject(ActivatedRoute);
  private readonly redirectService = inject(RedirectService);

  resetPasswordForm = this.fb.nonNullable.group({
    newPassword: ['', passwordValidators],
  });

  onSubmit(): void {
    if (this.resetPasswordForm.invalid) {
      this.resetPasswordForm.markAllAsTouched();
      return;
    }

    const { newPassword } = this.resetPasswordForm.getRawValue();
    const userId = this.route.snapshot.queryParamMap.get('userId');
    const resetToken = this.route.snapshot.queryParamMap.get('token');

    if (!userId || !resetToken) {
      return;
    }

    this.authService
      .resetPassword({
        userId,
        resetToken,
        newPassword,
      })
      .subscribe({
        next: (response) => {
          if (!response.data?.userAccountData) {
            throw new Error('Reset password response did not contain user account data.');
          }

          this.authState.setSession(response.data.userAccountData);
          this.redirectService.redirect();
        },

        error: (error) => this.handleResetPasswordError(error),
      });
  }

  passwordMasked = true;

  get newPassword() {
    return this.resetPasswordForm.controls.newPassword;
  }

  get showPasswordError(): boolean {
    return this.newPassword.invalid && (this.newPassword.dirty || this.newPassword.touched);
  }

  get requiredPasswordError(): boolean {
    return this.newPassword.hasError('required');
  }

  get passwordMinLengthError(): boolean {
    return this.newPassword.hasError('minlength');
  }

  private handleResetPasswordError(error: unknown): void {
    console.error('Reset password failed', error);
  }
}
