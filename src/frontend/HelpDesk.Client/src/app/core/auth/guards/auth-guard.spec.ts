import type { Mock, MockedObject } from 'vitest';
import { TestBed } from '@angular/core/testing';
import {
    ActivatedRouteSnapshot,
    provideRouter,
    Router,
    RouterStateSnapshot,
    UrlTree,
} from '@angular/router';
import { firstValueFrom, isObservable, of } from 'rxjs';
import { authGuard } from './auth-guard';
import { AuthStateService } from '../services/auth-state.service';
import { AuthService } from '../services/auth.service';

describe('authGuard', () => {
    let isHydrated: Mock;
    let initialize: Mock;
    let session: Mock;

    let authService: Pick<MockedObject<AuthService>, 'getAuthenticatedUser'>;

    const executeGuard = () =>
        TestBed.runInInjectionContext(
            () => authGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot)
        );

    beforeEach(() => {
        isHydrated = vi.fn().mockReturnValue(true);
        initialize = vi.fn().mockReturnValue(of(undefined));
        session = vi.fn().mockReturnValue(undefined);
        authService = {
            getAuthenticatedUser: vi.fn(),
        };

        initialize.mockImplementation(() => {
            session.mockReturnValue({
                authUserData: {
                    mustResetPassword: false,
                    roles: ['Admin'],
                },
            });

            return of(undefined);
        });

        TestBed.configureTestingModule({
            providers: [
                provideRouter([]),
                { provide: AuthService, useValue: authService },
                {
                    provide: AuthStateService,
                    useValue: {
                        isHydrated,
                        initialize,
                        session,
                    },
                },
            ],
        });
    });

    it('allows authenticated users after hydration', async () => {
        isHydrated.mockReturnValue(false);

        const result = executeGuard();

        expect(isObservable(result)).toBe(true);

        if (isObservable(result)) {
            expect(await firstValueFrom(result)).toBe(true);
        }
    });

    it('redirects unauthenticated users to login', () => {
        const result = executeGuard();
        const router = TestBed.inject(Router);

        expect(result instanceof UrlTree).toBe(true);
        if (result instanceof UrlTree) {
            expect(router.serializeUrl(result)).toBe('/auth/login');
        }
    });

    it('hydrates unknown state before deciding whether to allow access', async () => {
        isHydrated.mockReturnValue(false);
        session.mockReturnValue(undefined);

        const result = executeGuard();

        expect(initialize).toHaveBeenCalledTimes(1);

        expect(initialize).toHaveBeenCalledWith(authService);
        expect(isObservable(result)).toBe(true);
        if (isObservable(result)) {
            expect(await firstValueFrom(result)).toBe(true);
        }
    });
});
