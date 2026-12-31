import { TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { LayoutService } from '@/core/Services/layout.service';
import { TopbarComponent } from './topbar';

describe('TopbarComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TopbarComponent],
      providers: [provideTranslateService()],
    }).compileComponents();
  });

  it('keeps the same button when toggling navigation', () => {
    const fixture = TestBed.createComponent(TopbarComponent);
    const layout = TestBed.inject(LayoutService);
    fixture.detectChanges();
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('button');

    expect(button.getAttribute('aria-controls')).toBe('app-sidebar');
    expect(button.getAttribute('aria-expanded')).toBe('false');
    button.click();
    fixture.detectChanges();
    expect(layout.layoutState().overlayMenuActive).toBe(true);
    expect(fixture.nativeElement.querySelector('button')).toBe(button);
    expect(button.getAttribute('aria-expanded')).toBe('true');

    button.click();
    fixture.detectChanges();
    expect(button.getAttribute('aria-expanded')).toBe('false');
  });

  it('can return focus to the toggle', () => {
    const fixture = TestBed.createComponent(TopbarComponent);
    fixture.detectChanges();
    fixture.componentInstance.focusToggle();
    expect(document.activeElement).toBe(fixture.nativeElement.querySelector('button'));
  });
});