import { AuthStateService } from '@/core/auth/services/auth-state.service';
import { Component, computed, ElementRef, HostListener, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-user-menu',
  imports: [RouterLink],
  templateUrl: './user-menu.html',
  styleUrl: './user-menu.css',
})
export class MenuComponent {
  private readonly elementRef = inject(ElementRef<HTMLElement>);
  private readonly authState = inject(AuthStateService);
  readonly isMenuOpen = signal(false);

  readonly roles = computed(
    () => this.authState.session()?.authUserData.roles ?? [],
  );

  readonly userRole = computed(
    () => this.roles().join(', ') || 'No role assigned',
  );

  readonly mustResetPassword = computed(
    () => this.authState.session()?.authUserData.mustResetPassword ?? false,
  );

  toggleMenu(): void {
    this.isMenuOpen.update((value) => !value);
  }

  closeMenu(): void {
    this.isMenuOpen.set(false);
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target;

    if (
      target instanceof Node &&
      !this.elementRef.nativeElement.contains(target)
    ) {
      this.isMenuOpen.set(false);
    }
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    this.isMenuOpen.set(false);
  }
}
