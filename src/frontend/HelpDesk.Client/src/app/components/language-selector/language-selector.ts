import { Component, ElementRef, HostListener, inject, signal } from '@angular/core';
import { LanguageService } from '../../core/localization/language.service';

type Language = 'en' | 'ar';

@Component({
  selector: 'app-language-selector',
  imports: [],
  templateUrl: './language-selector.html',
  styleUrl: './language-selector.css',
})
export class LanguageSelectorComponent {
  private readonly elementRef = inject(ElementRef<HTMLElement>);
  readonly languageService = inject(LanguageService);
  readonly isOpen = signal(false);

  toggleDropdown(): void {
    this.isOpen.update((value) => !value);
  }

  protected selectLanguage(language: Language): void {
    this.languageService.setLanguage(language);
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
