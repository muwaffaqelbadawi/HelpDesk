import { Component } from '@angular/core';
import { LanguageSelectorComponent } from '../language-selector/language-selector';
import { ThemeSelectorComponent } from '../theme-selector/theme-selector';

@Component({
  selector: 'app-header',
  imports: [LanguageSelectorComponent, ThemeSelectorComponent],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class HeaderComponent {}