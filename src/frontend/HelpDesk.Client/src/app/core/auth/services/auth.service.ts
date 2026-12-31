import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, ApiResponseWithData } from '../../business/model/api-response';
import { LoginRequest } from '../../../features/auth/login/login-request';
import { environment } from '../../../../environments/environment';
import { changePasswordRequest } from '../../../features/auth/change-password/change-password-request';
import { changePasswordResponse } from '../../../features/auth/change-password/change-password-response';
import { resetPasswordResponse } from '../../../features/auth/reset-password/reset-password-response';
import { resetPasswordRequest } from '../../../features/auth/reset-password/reset-password-request';
import { LogoutAllResponse } from '@/features/auth/logout-all/logout-all-response';
import { TerminateUserSessionsResponse } from '@/features/auth/terminate-user-sessions/terminate-user-sessions-response';
import { AuthSessionData } from './auth-user-data';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);

  getAuthenticatedUser(): Observable<ApiResponseWithData<AuthSessionData>> {
    return this.http.get<ApiResponseWithData<AuthSessionData>>(
      `${environment.apiUrl}/auth/me`,
    );
  }

  login(request: LoginRequest)
    : Observable<ApiResponse> {
    return this.http
      .post<ApiResponse>(
        `${environment.apiUrl}/auth/login`,
        {
          username: request.username,
          password: request.password,
          staySignedIn: request.staySignedIn,
        },
      );
  }

  refreshToken(): Observable<ApiResponse> {
    return this.http.post<ApiResponse>(
      `${environment.apiUrl}/auth/refresh-token`,
      null,
    );
  }

  resetPassword(request: resetPasswordRequest)
    : Observable<ApiResponseWithData<resetPasswordResponse>> {
    return this.http
      .post<ApiResponseWithData<resetPasswordResponse>>(
        `${environment.apiUrl}/auth/reset-password`,
        request,
      );
  }

  changePassword(request: changePasswordRequest)
    : Observable<ApiResponseWithData<changePasswordResponse>> {
    return this.http
      .post<ApiResponseWithData<changePasswordResponse>>(
        `${environment.apiUrl}/auth/change-password`,
        request,
      );
  }

  logout(): Observable<ApiResponse> {
    return this.http
      .post<ApiResponse>(
        `${environment.apiUrl}/auth/logout`,
        null,
      );
  }

  logoutAll(): Observable<ApiResponseWithData<LogoutAllResponse>> {
    return this.http
      .post<ApiResponseWithData<LogoutAllResponse>>(
        `${environment.apiUrl}/auth/logout-all`,
        null,
      );
  }

  terminateUserSessions()
    : Observable<ApiResponseWithData<TerminateUserSessionsResponse>> {
    return this.http
      .post<ApiResponseWithData<TerminateUserSessionsResponse>>(
        `${environment.apiUrl}/auth/terminate-user-sessions`,
        null,
      );
  }





  forgotPassword(): Observable<ApiResponse> {
    return this.http.post<ApiResponse>(
      `${environment.apiUrl}/auth/forgot-password`,
      null,
    );
  }



}
