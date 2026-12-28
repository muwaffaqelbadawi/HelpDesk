import { describe, it, expect, beforeEach, afterEach, vi } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { AuthService } from './auth.service';
import { firstValueFrom, isObservable, of } from 'rxjs';
import { authGuard } from '../guards/auth-guard';
import { ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { AuthStateService } from './auth-state.service';
import { AuthUserData } from './auth-user-data';

describe('AuthStateService', () => {
  let authService: AuthService;
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });

    authService = TestBed.inject(AuthService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('should hydrate the authenticated user with the UserAccountData returned by UserService', async () => {

    const authUserData: AuthUserData = {
      mustResetPassword: false,
      roles: ['SuperAdmin'],
    };

    authService
      .getAuthenticatedUser = vi.fn().mockReturnValue(of(authUserData));

    const authState = TestBed.inject(AuthStateService);

    const guardResult = TestBed.runInInjectionContext(() => authGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot));

    const result = isObservable(guardResult)
      ? await firstValueFrom(guardResult)
      : await guardResult;

    expect(authService.getAuthenticatedUser).toHaveBeenCalledTimes(1);

    expect(authState.session()).toEqual({
      authUserData: authUserData,
    });

    expect(authState.isAuthenticated()).toBe(true);

    expect(result).toBe(true);
  });
});
