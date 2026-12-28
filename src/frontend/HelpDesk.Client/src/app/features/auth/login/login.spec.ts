import type { Mock } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AuthStateService } from '../../../core/auth/services/auth-state.service';
import { AuthService } from '../../../core/auth/services/auth.service';
import { RedirectService } from '../../../core/auth/services/redirect.service';
import { LoginComponent } from './login';
import { provideTranslateService } from '@ngx-translate/core';

describe('LoginComponent', () => {
    let login: Mock;
    let refreshSession: Mock;
    let isAuthenticated: Mock;
    let redirect: Mock;

    let component: LoginComponent;

    const response = {
        time: '2024-06-01T12:00:00Z',
        message: 'User logged in successfully.',
    };

    beforeEach(async () => {
        login = vi.fn().mockReturnValue(of(response));
        refreshSession = vi.fn().mockReturnValue(of(undefined));
        isAuthenticated = vi.fn().mockReturnValue(true);
        redirect = vi.fn();

        await TestBed.configureTestingModule({
            imports: [LoginComponent],
            providers: [
                { provide: AuthService, useValue: { login } },
                { provide: AuthStateService, useValue: { refreshSession, isAuthenticated } },
                { provide: RedirectService, useValue: { redirect } },
                provideTranslateService(),
            ],
        }).compileComponents();

        component = TestBed.createComponent(LoginComponent).componentInstance;
    });

    it('submits credentials, refreshes the session, and redirects after login', () => {
        component.loginForm.setValue({
            username: 'person@example.com',
            password: 'correct-password',
            staySignedIn: false,
        });

        component.onSubmit();

        expect(login).toHaveBeenCalledTimes(1);

        expect(login).toHaveBeenCalledWith({
            username: 'person@example.com',
            password: 'correct-password',
            staySignedIn: false,
        });

        expect(refreshSession).toHaveBeenCalledTimes(1);

        expect(refreshSession).toHaveBeenCalledWith(
            TestBed.inject(AuthService)
        );

        expect(isAuthenticated).toHaveBeenCalled();

        expect(redirect).toHaveBeenCalledTimes(1);

        expect(redirect).toHaveBeenCalledWith();
    });

    it('passes the persistent-login selection to the authentication service', () => {
        component.loginForm.setValue({
            username: 'person@example.com',
            password: 'correct-password',
            staySignedIn: true,
        });

        component.onSubmit();

        expect(login).toHaveBeenCalledTimes(1);

        expect(login).toHaveBeenCalledWith({
            username: 'person@example.com',
            password: 'correct-password',
            staySignedIn: true,
        });
    });
});
