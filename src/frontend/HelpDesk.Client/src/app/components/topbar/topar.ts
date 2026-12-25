import { Component, inject } from '@angular/core';
// import { AppLanguageSelectorComponent } from '@/core/localization/language-selector';
// import { AuthStateService } from '@/core/auth/services/auth-state.service';
import { ThemeService } from '@/core/auth/services/theme.service';
// import { AppUserMenuComponent } from '../user-menu/app-user-menu';
// import { NgClass } from '@angular/common';

@Component({
  selector: 'app-topbar',
  imports: [],
  templateUrl: './topbar.html',
  styleUrl: './topbar.css',
})
export class AppTopbarComponent {
  // readonly authState = inject(AuthStateService);
  readonly themeService = inject(ThemeService);

  isDarkMode = document.documentElement.classList.contains('dark-mode');

  toggleDarkMode(): void {
    this.isDarkMode = !this.isDarkMode;

    document.documentElement.classList.toggle(
      'dark-mode',
      this.isDarkMode
    );
  }
}
