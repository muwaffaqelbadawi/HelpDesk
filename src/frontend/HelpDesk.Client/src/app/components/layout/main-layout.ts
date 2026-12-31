import { Component, HostListener, signal, ViewChild, inject, OnDestroy } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { LayoutService } from '@/core/Services/layout.service';
import { SidebarComponent } from '../sidebar/sidebar';
import { TopbarComponent } from '../topbar/topbar';

@Component({
  selector: 'app-main-layout',
  imports: [SidebarComponent, RouterOutlet, TopbarComponent],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css',
})
export class MainLayoutComponent implements OnDestroy {
  readonly layoutService = inject(LayoutService);
  private readonly compactQuery = window.matchMedia('(max-width: 991px)');
  readonly isCompact = signal(this.compactQuery.matches);
  @ViewChild(TopbarComponent) private topbar?: TopbarComponent;

  constructor() {
    this.applyViewport(this.compactQuery.matches);
    this.compactQuery.addEventListener('change', this.onViewportChange);
  }

  private readonly onViewportChange = (event: MediaQueryListEvent): void => {
    this.applyViewport(event.matches);
  };

  private applyViewport(compact: boolean): void {
    this.isCompact.set(compact);
    if (compact) {
      this.layoutService.closeMenu();
    } else {
      this.layoutService.openMenu();
    }
  }

  closeDrawer(): void {
    this.layoutService.closeMenu();
    this.topbar?.focusToggle();
  }

  @HostListener('document:keydown.escape', ['$event'])
  onEscape(event: Event): void {
    if (this.layoutService.layoutState().overlayMenuActive && !event.defaultPrevented) {
      event.preventDefault();
      this.closeDrawer();
    }
  }

  ngOnDestroy(): void {
    this.compactQuery.removeEventListener('change', this.onViewportChange);
    this.layoutService.closeMenu();
  }
}