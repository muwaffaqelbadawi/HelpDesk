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
    let setSession: Mock;
    let redirect: Mock;
    let component: LoginComponent;

    const response = {
        time: '2024-06-01T12:00:00Z',
        message: 'User logged in successfully.',
        data: {
            userAccountData: {
                userId: 'user-id',
                userName: 'person',
                email: 'person@example.com',
                rowVersion: null,
                mustResetPassword: false,
                roles: [],
                employee: null,
            }
        }
    };

    beforeEach(async () => {
        login = vi.fn().mockReturnValue(of(response));

        setSession = vi.fn();
        redirect = vi.fn();

        await TestBed.configureTestingModule({
            imports: [LoginComponent],
            providers: [
                { provide: AuthService, useValue: { login } },
                { provide: AuthStateService, useValue: { setSession } },
                { provide: RedirectService, useValue: { redirect } },
                provideTranslateService(),
            ],
        }).compileComponents();

        component = TestBed.createComponent(LoginComponent).componentInstance;
    });

    it('submits credentials, stores the session, and redirects after login', () => {
        const userAccountData = {
            userId: 'user-id',
            userName: 'person',
            email: 'person@example.com',
            rowVersion: null,
            mustResetPassword: false,
            roles: [],
            employee: null,
        };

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
        expect(setSession).toHaveBeenCalledTimes(1);
        expect(setSession).toHaveBeenCalledWith(userAccountData);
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
