import { computed, inject, Injectable, signal } from "@angular/core";
import { LayoutStateService } from "./layout-state.service";
import { LayoutConfig } from "../Interfaces/layout-config";

@Injectable({
  providedIn: 'root',
})
export class LayoutService {
  private readonly layoutStateService = inject(LayoutStateService);

  readonly layoutState = this.layoutStateService.layoutState;

  private readonly _config: LayoutConfig = {
    menuMode: 'overlay',
  };

  readonly layoutConfig = signal<LayoutConfig>(this._config);

  readonly isOverlay = computed(
    () => this.layoutConfig().menuMode === 'overlay',
  );

  openMenu(): void {
    this.layoutState.update((state) => ({
      ...state,
      overlayMenuActive: true,
    }));
  }

  closeMenu(): void {
    this.layoutState.update((state) => ({
      ...state,
      overlayMenuActive: false,
    }));
  }

  onMenuToggle(): void {
    this.layoutState.update((state) => ({
      ...state,
      overlayMenuActive: !state.overlayMenuActive,
    }));
  }
}
