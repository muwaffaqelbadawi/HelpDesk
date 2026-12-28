import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Mock, describe, expect, it, beforeEach, vi } from 'vitest';
import { of, throwError } from 'rxjs';

import { LogoutComponent } from './logout';
import { RedirectService } from '@/core/auth/services/redirect.service';
import { AuthStateService } from '@/core/auth/services/auth-state.service';
import { AuthService } from '@/core/auth/services/auth.service';



describe('LogoutComponent', () => {
    let logout: Mock;
    let clearSession: Mock;
    let redirect: Mock;
    let isAuthenticated: Mock;

    let component: LogoutComponent;
    let fixture: ComponentFixture<LogoutComponent>;

    const response = {
        time: '2024-06-01T12:00:00Z',
        message: 'User logged out devices successfully.',
    };

    beforeEach(async () => {
        logout = vi.fn().mockReturnValue(of(response));
        isAuthenticated = vi.fn().mockReturnValue(true);
        clearSession = vi.fn();
        redirect = vi.fn();

        await TestBed.configureTestingModule({
            imports: [LogoutComponent],
            providers: [
                { provide: AuthService, useValue: { logout } },
                {
                    provide: AuthStateService,
                    useValue: { isAuthenticated, clearSession },
                },
                { provide: RedirectService, useValue: { redirect } },
            ],
        }).compileComponents();

        fixture = TestBed.createComponent(LogoutComponent);
        component = fixture.componentInstance;
    });

    it('should create', () => {
        expect(component).toBeTruthy();
    });

    it('should automatically log out the authenticated user on initialization', () => {
        fixture.detectChanges();

        expect(isAuthenticated).toHaveBeenCalledOnce();
        expect(logout).toHaveBeenCalledOnce();
    });

    it('should redirect without calling the backend when the user is unauthenticated', () => {
        isAuthenticated.mockReturnValue(false);

        fixture.detectChanges();

        expect(logout).not.toHaveBeenCalled();
        expect(clearSession).not.toHaveBeenCalled();
        expect(redirect).toHaveBeenCalledOnce();
    });

    it('should clear the session and redirect after successful logout', () => {
        fixture.detectChanges();

        expect(logout).toHaveBeenCalledOnce();
        expect(clearSession).toHaveBeenCalledOnce();
        expect(redirect).toHaveBeenCalledOnce();

        expect(logout.mock.invocationCallOrder[0])
            .toBeLessThan(clearSession.mock.invocationCallOrder[0]);

        expect(clearSession.mock.invocationCallOrder[0])
            .toBeLessThan(redirect.mock.invocationCallOrder[0]);
    });

    it('should display a logout error when the backend returns 401', () => {
        logout.mockReturnValue(
            throwError(() => new HttpErrorResponse({ status: 401 })),
        );

        fixture.detectChanges();

        expect(component.logoutError()).toBe('Logout failed.');
        expect(clearSession).not.toHaveBeenCalled();
        expect(redirect).not.toHaveBeenCalled();
    });

    it('should display an unexpected error for other backend failures', () => {
        logout.mockReturnValue(
            throwError(() => new HttpErrorResponse({ status: 500 })),
        );

        fixture.detectChanges();

        expect(component.logoutError()).toBe(
            'An unexpected error occurred.',
        );
        expect(clearSession).not.toHaveBeenCalled();
        expect(redirect).not.toHaveBeenCalled();
    });
});
