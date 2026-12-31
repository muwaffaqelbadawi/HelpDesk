
import { DOCUMENT, isPlatformBrowser } from '@angular/common';
import { inject, Injectable, PLATFORM_ID } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

export type Language = 'en' | 'ar';

@Injectable({
  providedIn: 'root',
})
export class LanguageService {
  private readonly document = inject(DOCUMENT);
  private readonly isBrowser = isPlatformBrowser(inject(PLATFORM_ID));
  private readonly translate = inject(TranslateService);

  private readonly storageKey = 'helpdesk-language';

  private _currentLanguage: Language = 'en';

  get currentLanguage(): Language {
    return this._currentLanguage;
  }

  initialize(): void {
    if (this.isBrowser) {
      this.initializeStoredPreference();
    }

    this.applyLanguage();
  }

  setLanguage(language: Language): void {
    this._currentLanguage = language;

    this.applyLanguage();

    if (this.isBrowser) {
      try {
        localStorage.setItem(this.storageKey, language);
      } catch {
        // Language remains active for the current application session.
      }
    }
  }

  private initializeStoredPreference(): void {
    try {
      const storedLanguage = localStorage.getItem(this.storageKey);

      if (storedLanguage === 'en' || storedLanguage === 'ar') {
        this._currentLanguage = storedLanguage;
      }
    } catch {
      // Use English when storage is unavailable.
    }
  }

  private applyLanguage(): void {
    const language = this._currentLanguage;

    this.translate.use(language).subscribe();

    this.document.documentElement.lang = language;
    this.document.documentElement.dir = language === 'ar' ? 'rtl' : 'ltr';
  }
}
