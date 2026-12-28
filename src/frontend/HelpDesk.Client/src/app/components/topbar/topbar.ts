import { Component, inject } from '@angular/core';
import { ThemeService } from '@/core/auth/services/theme.service';
import { LanguageSelectorComponent } from '@/core/localization/language-selector';
import { MenuComponent } from '../menu/menu';
import { LayoutService } from '@/core/Services/layout.service';
import { HeaderComponent } from '../header/header';


@Component({
  selector: 'app-topbar',
  imports: [HeaderComponent, LanguageSelectorComponent, MenuComponent],
  templateUrl: './topbar.html',
  styleUrl: './topbar.css',
})
export class TopbarComponent {
  readonly themeService = inject(ThemeService);
  readonly layoutService = inject(LayoutService);

  isDarkMode = document.documentElement.classList.contains('dark-mode');

  toggleDarkMode(): void {
    this.isDarkMode = !this.isDarkMode;

    document.documentElement.classList.toggle(
      'dark-mode',
      this.isDarkMode
    );
  }
}
