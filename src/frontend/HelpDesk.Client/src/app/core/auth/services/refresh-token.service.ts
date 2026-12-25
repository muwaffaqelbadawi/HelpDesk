import { Injectable, inject } from '@angular/core';
import { Observable, finalize, shareReplay } from 'rxjs';
import { AuthService } from './auth.service';
import { ApiResponse } from '../../business/model/api-response';

@Injectable({
  providedIn: 'root',
})
export class TokenRefreshService {
  private readonly authService = inject(AuthService);

  private refreshRequest$: Observable<ApiResponse> | null = null;

  refresh(): Observable<ApiResponse> {
    if (!this.refreshRequest$) {
      this.refreshRequest$ = this.authService.refreshToken().pipe(
        finalize(() => {
          this.refreshRequest$ = null;
        }),
        shareReplay(1),
      );
    }

    return this.refreshRequest$;
  }
}
