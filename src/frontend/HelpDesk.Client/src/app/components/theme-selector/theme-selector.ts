import { Component, ElementRef, HostListener, inject, signal } from "@angular/core";
import { AppThemeService } from '@/core/auth/services/theme.service';

type ThemePreference = 'system' | 'light' | 'dark';

@Component({
  selector: 'app-theme-selector',
  imports: [],
  templateUrl: './theme-selector.html',
  styleUrl: './theme-selector.css',
})
export class ThemeSelectorComponent {
  private readonly elementRef = inject(ElementRef<HTMLElement>);
  readonly themeService = inject(AppThemeService);

  readonly isOpen = signal(false);

  isDarkMode = document.documentElement.classList.contains('dark-mode');

  toggleDropdown(): void {
    this.isOpen.update((value) => !value);
  }

  toggleDarkMode(): void {
    this.isDarkMode = !this.isDarkMode;

    document.documentElement.classList.toggle(
      'dark-mode',
      this.isDarkMode
    );
  }

  protected selectTheme(theme: ThemePreference): void {
    this.themeService.setTheme(theme);
    this.isOpen.set(false);
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target;

    if (
      target instanceof Node &&
      !this.elementRef.nativeElement.contains(target)
    ) {
      this.isOpen.set(false);
    }
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    this.isOpen.set(false);
  }
}
