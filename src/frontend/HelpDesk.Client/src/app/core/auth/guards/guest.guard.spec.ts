import type { Mock } from 'vitest';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { firstValueFrom, isObservable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { authInterceptor } from '../interceptors/auth.interceptor';
import { AuthStateService } from '../services/auth-state.service';
import { RedirectService } from '../services/redirect.service';
import { guestGuard } from './guest.guard';
import { routes } from '../../../app.routes';
import { AuthUserData } from '../services/auth-user-data';

describe('guestGuard', () => {
    const authUserData: AuthUserData = {
        mustResetPassword: false,
        roles: ['SuperAdmin'],
    };

    let authState: AuthStateService;
    let httpTestingController: HttpTestingController;
    let redirect: Mock;

    const executeGuard = () => TestBed.runInInjectionContext(() => guestGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot));



    beforeEach(() => {
        redirect = vi.fn();
        TestBed.configureTestingModule({
            providers: [
                provideHttpClient(withInterceptors([authInterceptor])),
                provideHttpClientTesting(),
                { provide: RedirectService, useValue: { redirect } },
            ],
        });

        authState = TestBed.inject(AuthStateService);
        httpTestingController = TestBed.inject(HttpTestingController);
    });

    afterEach(() => {
        httpTestingController.verify();
    });

    it('is registered on the login route', () => {
        const loginRoute = routes.find((route) => route.path === 'auth/login');

        expect(loginRoute?.canActivate).toContain(guestGuard);
    });

    it('allows an already hydrated unauthenticated visitor without making auth requests', () => {
        authState.clearSession();

        expect(executeGuard()).toBe(true);
        expect(redirect).not.toHaveBeenCalled();
        httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });

    it('reuses hydrated authenticated state and delegates the destination', () => {
        authState.setSession(authUserData);

        expect(executeGuard()).toBe(false);
        expect(redirect).toHaveBeenCalledTimes(1);
        expect(redirect).toHaveBeenCalledWith();
        httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });

    it('hydrates an unknown session once before allowing an unauthenticated visitor', async () => {
        const result = executeGuard();
        expect(isObservable(result)).toBe(true);
        if (!isObservable(result)) {
            expect.fail('Expected the guest guard to wait for session hydration.');
        }
        const guardResult = firstValueFrom(result);

        const authenticatedUserRequest = httpTestingController.expectOne(`${environment.apiUrl}/auth/me`);
        expect(authenticatedUserRequest.request.method).toBe('GET');
        authenticatedUserRequest.flush({}, { status: 401, statusText: 'Unauthorized' });

        const refreshRequest = httpTestingController.expectOne(`${environment.apiUrl}/auth/refresh-token`);
        expect(refreshRequest.request.method).toBe('POST');
        refreshRequest.flush({}, { status: 401, statusText: 'Unauthorized' });

        expect(await guardResult).toBe(true);
        expect(authState.isHydrated()).toBe(true);
        expect(authState.isAuthenticated()).toBe(false);
        expect(redirect).not.toHaveBeenCalled();
        httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });

    it('hydrates an authenticated direct visit and blocks login after one refresh and retry', async () => {
        const result = executeGuard();
        expect(isObservable(result)).toBe(true);
        if (!isObservable(result)) {
            expect.fail('Expected the guest guard to wait for session hydration.');
        }

        const guardResult = firstValueFrom(result);
        const requests: string[] = [];
        const authenticatedUserRequest = httpTestingController.expectOne(`${environment.apiUrl}/auth/me`);
        expect(authenticatedUserRequest.request.method).toBe('GET');
        requests.push(`${authenticatedUserRequest.request.method} ${authenticatedUserRequest.request.url}`);
        authenticatedUserRequest.flush({}, { status: 401, statusText: 'Unauthorized' });

        const refreshRequest = httpTestingController.expectOne(`${environment.apiUrl}/auth/refresh-token`);
        expect(refreshRequest.request.method).toBe('POST');
        requests.push(`${refreshRequest.request.method} ${refreshRequest.request.url}`);
        refreshRequest.flush({
            message: 'Token refreshed successfully',
            time: '2026-12-25T18:00:00Z',
        });

        const retryRequest = httpTestingController.expectOne(`${environment.apiUrl}/auth/me`);
        expect(retryRequest.request.method).toBe('GET');
        requests.push(`${retryRequest.request.method} ${retryRequest.request.url}`);
        retryRequest.flush(
            {
                message: 'User logged in successfully.',
                time: '2026-12-25T18:00:00Z',
                data: {
                    authUserData: authUserData,
                },
            },
        );

        expect(await guardResult).toBe(false);
        expect(requests).toEqual([
            `GET ${environment.apiUrl}/auth/me`,
            `POST ${environment.apiUrl}/auth/refresh-token`,
            `GET ${environment.apiUrl}/auth/me`,
        ]);
        expect(authState.isAuthenticated()).toBe(true);
        expect(authState.session()).toEqual({
            authUserData,
        });
        expect(redirect).toHaveBeenCalledTimes(1);
        expect(redirect).toHaveBeenCalledWith();
        httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });

    it('allows login after current-user recovery fails and clears auth state', async () => {
        const result = executeGuard();
        expect(isObservable(result)).toBe(true);
        if (!isObservable(result)) {
            expect.fail('Expected the guest guard to wait for session hydration.');
        }
        const guardResult = firstValueFrom(result);

        httpTestingController
            .expectOne(`${environment.apiUrl}/auth/me`)
            .flush({}, { status: 401, statusText: 'Unauthorized' });
        httpTestingController
            .expectOne(`${environment.apiUrl}/auth/refresh-token`)
            .flush({}, { status: 401, statusText: 'Unauthorized' });

        expect(await guardResult).toBe(true);
        expect(authState.isHydrated()).toBe(true);
        expect(authState.isAuthenticated()).toBe(false);
        expect(authState.session()).toBeNull();
        expect(redirect).not.toHaveBeenCalled();
        httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });
});
