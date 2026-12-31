import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { AuthStateService } from '@/core/auth/services/auth-state.service';
import { LayoutService } from '@/core/Services/layout.service';
import { SidebarComponent } from './sidebar';

describe('SidebarComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SidebarComponent],
      providers: [provideRouter([]), provideTranslateService()],
    }).compileComponents();
  });

  it('shows admin navigation and the authenticated role with the logout link', () => {
    TestBed.inject(AuthStateService).setSession({ mustResetPassword: false, roles: ['Admin'] });
    TestBed.inject(LayoutService).openMenu();
    const fixture = TestBed.createComponent(SidebarComponent);
    fixture.detectChanges();
    const element: HTMLElement = fixture.nativeElement;

    expect(element.querySelector('a[href="/dashboard"]')).toBeTruthy();
    expect(element.querySelector('a[href="/tickets"]')).toBeNull();
    expect(element.querySelector('.account-role')?.textContent?.trim()).toBe('Admin');
    expect(element.querySelector('a[href="/auth/logout"]')).toBeTruthy();
  });

  it('keeps desktop links available with labels and tooltips when collapsed', () => {
    TestBed.inject(AuthStateService).setSession({ mustResetPassword: false, roles: ['Admin'] });
    const layout = TestBed.inject(LayoutService);
    layout.closeMenu();
    const fixture = TestBed.createComponent(SidebarComponent);
    fixture.detectChanges();
    const sidebar: HTMLElement = fixture.nativeElement.querySelector('aside');
    const link: HTMLAnchorElement = sidebar.querySelector('a[href="/dashboard"]')!;
    expect(sidebar.classList.contains('rail')).toBe(true);
    expect(sidebar.hasAttribute('inert')).toBe(false);
    expect(link.getAttribute('title')).toBeTruthy();
    expect(link.querySelector('span')?.textContent?.trim()).toBeTruthy();
    layout.openMenu();
    fixture.detectChanges();
    expect(sidebar.classList.contains('rail')).toBe(false);
    expect(link.hasAttribute('title')).toBe(false);
  });
  it('opens the account menu and dismisses it with Escape or an outside click', () => {
    TestBed.inject(AuthStateService).setSession({ mustResetPassword: false, roles: ['Support'] });
    const layout = TestBed.inject(LayoutService);
    layout.closeMenu();
    const fixture = TestBed.createComponent(SidebarComponent);
    fixture.detectChanges();
    const element: HTMLElement = fixture.nativeElement;
    const toggle: HTMLButtonElement = element.querySelector('.account-toggle')!;
    const menu: HTMLElement = element.querySelector('.account-menu')!;
    expect(toggle.textContent).toContain('Support');
    expect(menu.hidden).toBe(true);
    toggle.click();
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-expanded')).toBe('true');
    expect(menu.hidden).toBe(false);
    expect(menu.querySelectorAll('.account-entry')).toHaveLength(2);
    expect(menu.querySelector('.account-entry a, .account-entry button')).toBeNull();
    expect(menu.querySelector('a[href="/auth/logout"]')).toBeTruthy();
    toggle.focus();
    toggle.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape', bubbles: true }));
    fixture.detectChanges();
    expect(menu.hidden).toBe(true);
    expect(document.activeElement).toBe(toggle);
    toggle.click();
    fixture.detectChanges();
    document.body.click();
    fixture.detectChanges();
    expect(menu.hidden).toBe(true);
  });

  it('closes the account menu when the mobile drawer closes', () => {
    const layout = TestBed.inject(LayoutService);
    layout.openMenu();
    const fixture = TestBed.createComponent(SidebarComponent);
    fixture.componentRef.setInput('compact', true);
    fixture.detectChanges();
    const toggle: HTMLButtonElement = fixture.nativeElement.querySelector('.account-toggle');
    toggle.click();
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-expanded')).toBe('true');
    layout.closeMenu();
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-expanded')).toBe('false');
  });
  it('requests drawer dismissal on compact navigation', () => {
    const fixture = TestBed.createComponent(SidebarComponent);
    fixture.componentRef.setInput('compact', true);
    const onClose = vi.fn();
    fixture.componentInstance.drawerClosed.subscribe(onClose);
    fixture.componentInstance.onNavigate();
    expect(onClose).toHaveBeenCalledOnce();
  });
});