import { Component, computed, effect, ElementRef, HostListener, inject, input, output, signal, viewChild } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthStateService } from '@/core/auth/services/auth-state.service';
import { LayoutService } from '@/core/Services/layout.service';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, TranslatePipe],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
})
export class SidebarComponent {
  readonly layoutService = inject(LayoutService);
  private readonly authState = inject(AuthStateService);
  readonly compact = input(false);
  readonly drawerClosed = output<void>();
  readonly accountMenuOpen = signal(false);
  private readonly accountArea = viewChild<ElementRef<HTMLElement>>('accountArea');
  private readonly accountToggle = viewChild<ElementRef<HTMLButtonElement>>('accountToggle');

  constructor() {
    effect(() => {
      if (this.compact() && !this.layoutService.layoutState().overlayMenuActive) {
        this.closeAccountMenu();
      }
    });
  }

  private readonly roles = computed(() => this.authState.session()?.authUserData.roles ?? []);
  readonly userRole = computed(() => this.roles().join(', ') || '');
  readonly isAdmin = computed(() => this.roles().includes('Admin') || this.roles().includes('SuperAdmin'));
  readonly isSupport = computed(() => this.roles().includes('Agent') || this.roles().includes('Support'));

  toggleAccountMenu(): void {
    this.accountMenuOpen.update((open) => !open);
  }

  closeAccountMenu(): void {
    this.accountMenuOpen.set(false);
  }

  onAccountEscape(event: Event): void {
    if (!this.accountMenuOpen()) return;
    event.preventDefault();
    event.stopPropagation();
    this.closeAccountMenu();
    this.accountToggle()?.nativeElement.focus();
  }

  onAccountFocusOut(event: FocusEvent): void {
    if (!(event.relatedTarget instanceof Node) || !this.accountArea()?.nativeElement.contains(event.relatedTarget)) {
      this.closeAccountMenu();
    }
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (event.target instanceof Node && !this.accountArea()?.nativeElement.contains(event.target)) {
      this.closeAccountMenu();
    }
  }

  onNavigate(): void {
    this.closeAccountMenu();
    if (this.compact()) {
      this.drawerClosed.emit();
    }
  }
}