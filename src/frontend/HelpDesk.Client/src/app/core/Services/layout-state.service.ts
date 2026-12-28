import { Injectable, signal } from '@angular/core';

export interface LayoutState {
  overlayMenuActive: boolean;
  staticMenuDesktopInactive: boolean;
  staticMenuMobileActive: boolean;
}

@Injectable({
  providedIn: 'root',
})
export class LayoutStateService {
  readonly layoutState = signal<LayoutState>({
    overlayMenuActive: false,
    staticMenuDesktopInactive: false,
    staticMenuMobileActive: false,
  });
}
