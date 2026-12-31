import { DOCUMENT, isPlatformBrowser } from '@angular/common';
import { computed, inject, Injectable, PLATFORM_ID, signal } from '@angular/core';

export type Theme = 'system' | 'light' | 'dark';

@Injectable({
  providedIn: 'root',
})
export class AppThemeService {
  private readonly document = inject(DOCUMENT);
  private readonly isBrowser = isPlatformBrowser(inject(PLATFORM_ID));

  private readonly storageKey = 'helpdesk-theme';

  private readonly _theme = signal<Theme>('system');
  private readonly _systemPrefersDark = signal(false);

  readonly theme = this._theme.asReadonly();

  readonly isDarkMode = computed(() =>
    this._theme() === 'dark' ||
    (this._theme() === 'system' && this._systemPrefersDark()),
  );

  private mediaQuery?: MediaQueryList;

  initialize(): void {
    if (this.isBrowser) {
      this.initializeSystemPreference();
      this.initializeStoredPreference();
    }

    this.applyTheme();
  }

  setTheme(theme: Theme): void {
    this._theme.set(theme);

    this.applyTheme();

    if (this.isBrowser) {
      try {
        localStorage.setItem(this.storageKey, theme);
      } catch {
        // Theme remains active for the current application session.
      }
    }
  }

  toggleTheme(): void {
    this.setTheme(this.isDarkMode() ? 'light' : 'dark');
  }

  private initializeSystemPreference(): void {
    this.mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');

    this._systemPrefersDark.set(this.mediaQuery.matches);

    this.mediaQuery.addEventListener('change', this.onSystemThemeChange);
  }

  private initializeStoredPreference(): void {
    try {
      const storedTheme = localStorage.getItem(this.storageKey);

      if (
        storedTheme === 'system' ||
        storedTheme === 'light' ||
        storedTheme === 'dark'
      ) {
        this._theme.set(storedTheme);
      }
    } catch {
      // Use the default system preference when storage is unavailable.
    }
  }

  private readonly onSystemThemeChange = (event: MediaQueryListEvent): void => {
    this._systemPrefersDark.set(event.matches);

    if (this._theme() === 'system') {
      this.applyTheme();
    }
  };

  private applyTheme(): void {
    this.document.documentElement.classList.toggle(
      'dark-mode',
      this.isDarkMode(),
    );
  }
}
