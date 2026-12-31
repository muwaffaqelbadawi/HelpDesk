import { Location } from '@angular/common';
import { ApplicationInitStatus } from '@angular/core';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TranslateLoader, TranslateNoOpLoader } from '@ngx-translate/core';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { environment } from '../environments/environment';
import { authGuard } from './core/auth/guards/auth-guard';
import { guestGuard } from './core/auth/guards/guest.guard';
import { AuthStateService } from './core/auth/services/auth-state.service';
import { RedirectService } from './core/auth/services/redirect.service';
import { appConfig } from './app.config';
import { AuthUserData } from './core/auth/services/auth-user-data';

describe('app initialization', () => {
    function startInitializationAt(path: string) {
        TestBed.configureTestingModule({
            providers: [
                ...appConfig.providers,
                provideHttpClientTesting(),
                { provide: TranslateLoader, useClass: TranslateNoOpLoader },
                { provide: Location, useValue: { path: () => path } },
            ],
        });

        return {
            authState: TestBed.inject(AuthStateService),
            httpTestingController: TestBed.inject(HttpTestingController),
            donePromise: TestBed.inject(ApplicationInitStatus).donePromise,
        };
    }

    afterEach(() => {
        try {
            TestBed.inject(HttpTestingController).verify();
        } finally {
            TestBed.resetTestingModule();
        }
    });

    it('defers login-page hydration to the guest guard', async () => {
        const { authState, httpTestingController, donePromise } = startInitializationAt('/auth/login');

        await donePromise;

        expect(authState.isHydrated()).toBe(false);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });

    [
        '/auth/login?returnUrl=%2Fdashboard',
        '/auth/login#section',
        '/auth/login/',
    ].forEach((path) => {
        it(`defers hydration for login URL ${path}`, async () => {
            const { authState, httpTestingController, donePromise } = startInitializationAt(path);

            await donePromise;

            expect(authState.isHydrated()).toBe(false);

            httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
            httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
        });
    });


    it('hydrates authenticated user state on non-login routes', async () => {
        const { authState, httpTestingController, donePromise } =
            startInitializationAt('/dashboard');

        const authUserData: AuthUserData = {
            mustResetPassword: false,
            roles: ['SuperAdmin'],
        };

        // 1. Expect the initial current-user request.
        const currentUserRequest = httpTestingController.expectOne(
            `${environment.apiUrl}/auth/me`
        );

        expect(currentUserRequest.request.method).toBe('GET');

        // 2. Before the response, the session is not hydrated.
        expect(authState.session()).toBeNull();

        // 3. Return a successful current-user response.
        currentUserRequest.flush({
            message: 'User retrieved successfully.',
            time: '2026-12-25T18:00:00Z',
            data: {
                authUserData,
            },
        });

        // 4. Wait for application initialization to finish.
        await donePromise;

        // 5. Verify the resulting authentication state.
        expect(authState.isHydrated()).toBe(true);
        expect(authState.session()).toEqual({
            authUserData,
        });
        expect(authState.isAuthenticated()).toBe(true);

        // 6. No token refresh should have been necessary.
        httpTestingController.expectNone(
            `${environment.apiUrl}/auth/refresh-token`
        );
    });

    it('reuses bootstrap hydration when an authenticated user later navigates to login', async () => {
        const { authState, httpTestingController, donePromise } =
            startInitializationAt('/dashboard');

        const authUserData: AuthUserData = {
            mustResetPassword: false,
            roles: ['SuperAdmin'],
        };

        // 1. Expect the bootstrap current-user request.
        const authenticatedUserRequest = httpTestingController.expectOne(
            `${environment.apiUrl}/auth/me`
        );

        expect(authenticatedUserRequest.request.method).toBe('GET');

        // 2. Return an authenticated user.
        authenticatedUserRequest.flush({
            message: 'User retrieved successfully.',
            time: '2026-12-25T18:00:00Z',
            data: {
                authUserData,
            },
        });

        // 3. Wait until bootstrap hydration finishes.
        await donePromise;

        expect(authState.isHydrated()).toBe(true);
        expect(authState.session()).toEqual({
            authUserData,
        });
        expect(authState.isAuthenticated()).toBe(true);

        // 4. Spy on the redirect service.
        const redirect = vi.spyOn(
            TestBed.inject(RedirectService),
            'redirect'
        ).mockReturnValue(undefined);

        // 5. Simulate navigation to a guest-only route.
        const guardResult = TestBed.runInInjectionContext(() =>
            guestGuard(
                {} as ActivatedRouteSnapshot,
                {} as RouterStateSnapshot
            )
        );

        // 6. Authenticated users cannot access guest-only routes.
        expect(guardResult).toBe(false);
        expect(redirect).toHaveBeenCalledTimes(1);
        expect(redirect).toHaveBeenCalledWith();

        // 7. Existing hydration must be reused.
        httpTestingController.expectNone(
            `${environment.apiUrl}/auth/me`
        );
        httpTestingController.expectNone(
            `${environment.apiUrl}/auth/refresh-token`
        );
    });


    it('clears authentication state when current-user initialization fails', async () => {
        const { authState, httpTestingController, donePromise } = startInitializationAt('/dashboard');

        httpTestingController
            .expectOne(`${environment.apiUrl}/auth/me`)
            .flush({}, { status: 500, statusText: 'Server Error' });

        await donePromise;

        expect(authState.isHydrated()).toBe(true);
        expect(authState.isAuthenticated()).toBe(false);
        expect(authState.session()).toBeNull();
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });

    it('marks backend unavailable when current-user initialization cannot connect', async () => {
        const { authState, httpTestingController, donePromise } = startInitializationAt('/dashboard');

        httpTestingController
            .expectOne(`${environment.apiUrl}/auth/me`)
            .error(new ProgressEvent('error'));

        await donePromise;

        expect(authState.isHydrated()).toBe(true);
        expect(authState.backendUnavailable()).toBe(true);
        expect(authState.isAuthenticated()).toBe(false);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });

    it('refreshes once and retries current-user retrieval after an expired access token response', async () => {
        const { authState, httpTestingController, donePromise } = startInitializationAt('/dashboard');
        const requestSequence: string[] = [];
        const initialRequest = httpTestingController.expectOne(`${environment.apiUrl}/auth/me`);

        const authUserData: AuthUserData = {
            mustResetPassword: false,
            roles: ['SuperAdmin'],
        };

        expect(initialRequest.request.method).toBe('GET');

        requestSequence.push(`${initialRequest.request.method} ${initialRequest.request.url}`);
        initialRequest.flush({}, { status: 401, statusText: 'Unauthorized' });

        const refreshRequest = httpTestingController.expectOne(`${environment.apiUrl}/auth/refresh-token`);
        expect(refreshRequest.request.method).toBe('POST');
        requestSequence.push(`${refreshRequest.request.method} ${refreshRequest.request.url}`);
        refreshRequest.flush({}, { status: 200, statusText: 'OK' });

        const retryRequest = httpTestingController.expectOne(`${environment.apiUrl}/auth/me`);
        expect(retryRequest.request.method).toBe('GET');
        requestSequence.push(`${retryRequest.request.method} ${retryRequest.request.url}`);
        retryRequest.flush({
            message: 'User retrieved successfully.',
            time: '2026-12-25T18:00:00Z',
            data: {
                authUserData,
            },
        });

        await donePromise;

        expect(requestSequence).toEqual([
            `GET ${environment.apiUrl}/auth/me`,
            `POST ${environment.apiUrl}/auth/refresh-token`,
            `GET ${environment.apiUrl}/auth/me`,
        ]);
        expect(authState.session()).toEqual(
            {
                authUserData: authUserData,
            }
        );
        expect(authState.isAuthenticated()).toBe(true);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });

    it('clears authentication state after refresh fails and preserves protected-route behavior', async () => {
        const { authState, httpTestingController, donePromise } = startInitializationAt('/dashboard');

        httpTestingController
            .expectOne(`${environment.apiUrl}/auth/me`)
            .flush({}, { status: 401, statusText: 'Unauthorized' });
        httpTestingController
            .expectOne(`${environment.apiUrl}/auth/refresh-token`)
            .flush({}, { status: 401, statusText: 'Unauthorized' });

        await donePromise;

        expect(authState.isHydrated()).toBe(true);
        expect(authState.session()).toBeNull();
        expect(authState.isAuthenticated()).toBe(false);
        const guardResult = TestBed.runInInjectionContext(() => authGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot));
        expect(guardResult instanceof UrlTree).toBe(true);
        if (guardResult instanceof UrlTree) {
            expect(TestBed.inject(Router).serializeUrl(guardResult)).toBe('/auth/login');
        }
        httpTestingController.expectNone(`${environment.apiUrl}/auth/me`);
        httpTestingController.expectNone(`${environment.apiUrl}/auth/refresh-token`);
    });
});
