import { DOCUMENT, isPlatformBrowser } from '@angular/common';
import { computed, inject, Injectable, PLATFORM_ID, signal } from '@angular/core';

export type Theme = 'light' | 'dark';

@Injectable({
  providedIn: 'root',
})
export class ThemeService {
  private readonly document = inject(DOCUMENT);
  private readonly isBrowser = isPlatformBrowser(inject(PLATFORM_ID));

  private readonly storageKey = 'helpdesk-theme';

  private readonly _theme = signal<Theme>('light');

  readonly theme = this._theme.asReadonly();
  readonly isDarkMode = computed(() => this._theme() === 'dark');

  initialize(): void {
    let theme: Theme = 'light';

    if (this.isBrowser) {
      try {
        const storedTheme = localStorage.getItem(this.storageKey);

        if (storedTheme === 'light' || storedTheme === 'dark') {
          theme = storedTheme;
        }
      } catch {
        // Use the default theme when storage is unavailable.
      }
    }

    this.setTheme(theme);
  }

  toggleTheme(): void {
    this.setTheme(this.isDarkMode() ? 'light' : 'dark');
  }

  setTheme(theme: Theme): void {
    this._theme.set(theme);

    this.document.documentElement.classList.toggle(
      'dark-mode',
      theme === 'dark',
    );

    if (this.isBrowser) {
      try {
        localStorage.setItem(this.storageKey, theme);
      } catch {
        // Theme remains active for the current application session.
      }
    }
  }
}
