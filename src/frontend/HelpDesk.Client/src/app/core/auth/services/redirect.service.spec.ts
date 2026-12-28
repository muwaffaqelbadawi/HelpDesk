import type { Mock } from 'vitest';
import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { AuthStateService } from './auth-state.service';
import { RedirectService } from './redirect.service';

describe('RedirectService', () => {
    let authState: AuthStateService;
    let navigate: Mock;
    let redirectService: RedirectService;

    beforeEach(() => {
        navigate = vi.fn().mockResolvedValue(true);

        TestBed.configureTestingModule({
            providers: [
                AuthStateService,
                RedirectService,
                provideHttpClient(),
                {
                    provide: Router,
                    useValue: { navigate },
                },
            ],
        });

        authState = TestBed.inject(AuthStateService);
        redirectService = TestBed.inject(RedirectService);
    });

    it('routes Admin and SuperAdmin users to the dashboard', () => {
        ['Admin', 'SuperAdmin'].forEach((role) => {
            navigate.mockClear();
            authState.setSession({
                mustResetPassword: false,
                roles: [role],
            });

            redirectService.redirect();

            expect(navigate).toHaveBeenCalledTimes(1);

            expect(navigate).toHaveBeenCalledWith(['/dashboard']);
        });
    });

    it('routes regular users to home', () => {
        authState.setSession({
            mustResetPassword: false,
            roles: ['Agent', 'Support'],
        });

        redirectService.redirect();

        expect(navigate).toHaveBeenCalledTimes(1);

        expect(navigate).toHaveBeenCalledWith(['/home']);
    });

    it('prioritizes the password-reset route for users who must reset their password', () => {
        authState.setSession({
            mustResetPassword: true,
            roles: ['Admin', 'SuperAdmin', 'Agent', 'Support'],
        });

        redirectService.redirect();

        expect(navigate).toHaveBeenCalledTimes(1);

        expect(navigate).toHaveBeenCalledWith(['/auth/change-password']);
    });

    it('redirects unauthenticated users to login', () => {
        redirectService.redirect();

        expect(navigate).toHaveBeenCalledTimes(1);
        expect(navigate).toHaveBeenCalledWith(['/auth/login']);
    });
});
