import { Component, ElementRef, inject, ViewChild } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { LayoutService } from '@/core/Services/layout.service';

@Component({
  selector: 'app-topbar',
  imports: [TranslatePipe],
  templateUrl: './topbar.html',
  styleUrl: './topbar.css',
})
export class TopbarComponent {
  readonly layoutService = inject(LayoutService);
  @ViewChild('toggle', { read: ElementRef }) private toggle?: ElementRef<HTMLButtonElement>;

  focusToggle(): void {
    this.toggle?.nativeElement.focus();
  }
}