import type { Mock } from 'vitest';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CreateUserAccountComponent } from './create-user-account';
import { RedirectService } from '@/core/auth/services/redirect.service';
import { AuthStateService } from '@/core/auth/services/auth-state.service';
import { AuthService } from '@/core/auth/services/auth.service';
import { provideTranslateService } from '@ngx-translate/core';
import { of } from 'rxjs';
import { UserService } from '@/core/business/services/user.service';

describe('CreateUserAccountComponent', () => {
    let createUserAccount: Mock;
    let setSession: Mock;
    let redirect: Mock;
    let component: CreateUserAccountComponent;
    let fixture: ComponentFixture<CreateUserAccountComponent>;

    const response = {
        time: '2024-06-01T12:00:00Z',
        message: 'User logged in successfully.',
        data: {
            userAccountData: {
                userId: 'user-id',
                userName: 'person',
                email: 'person@example.com',
                rowVersion: null,
                mustResetPassword: false,
                roles: [],
                employee: null,
            }
        }
    };

    beforeEach(async () => {
        createUserAccount = vi.fn().mockReturnValue(of(response));

        setSession = vi.fn();
        redirect = vi.fn();

        await TestBed.configureTestingModule({
            imports: [CreateUserAccountComponent],
            providers: [
                { provide: AuthService, useValue: { createUserAccount } },
                { provide: AuthStateService, useValue: { setSession } },
                { provide: RedirectService, useValue: { redirect } },
                {
                    provide: UserService,
                    useValue: { getCurrentUser: vi.fn().mockReturnValue(of(null)) }
                },
                provideTranslateService(),
            ],
        }).compileComponents();

        fixture = TestBed.createComponent(CreateUserAccountComponent);
        component = fixture.componentInstance;
        fixture.detectChanges();
        await fixture.whenStable();
    });

    it('renders the external create-user-account template', () => {
        expect(component).toBeTruthy();
        expect(fixture.nativeElement.querySelector('form')).not.toBeNull();
        expect(fixture.nativeElement.querySelector('p-card')).not.toBeNull();
        expect(fixture.nativeElement.querySelector('#username')).not.toBeNull();
        expect(fixture.nativeElement.querySelector('#email')).not.toBeNull();
        expect(fixture.nativeElement.querySelector('#countryId')).not.toBeNull();
    });

    function rulesFor(element: Element, rules: CSSRuleList | undefined = document.styleSheets[0]?.cssRules): CSSStyleRule[] {
        if (!rules) return [];
        return Array.from(rules).filter((rule): rule is CSSStyleRule =>
            rule instanceof CSSStyleRule && element.matches(rule.selectorText)
        );
    }

    function componentRules(element: Element): CSSStyleRule[] {
        return Array.from(document.styleSheets).flatMap(sheet => rulesFor(element, sheet.cssRules));
    }

    it('returns only matching style rules and ignores other rule types', () => {
        const style = document.createElement('style');
        style.textContent = '.target { color: red } .other { color: blue } @media (max-width: 1px) { .target { color: green } }';
        document.head.appendChild(style);
        try {
            const sheet = style.sheet;
            if (!sheet) throw new Error('Expected a stylesheet');
            const target = document.createElement('div');
            target.className = 'target';
            expect(sheet.cssRules[2]).toBeInstanceOf(CSSMediaRule);
            expect(rulesFor(target, sheet.cssRules)).toEqual([sheet.cssRules[0]]);
            expect(rulesFor(target, undefined).every(rule => rule instanceof CSSStyleRule)).toBe(true);
        } finally {
            style.remove();
        }
    });

    it('defines the responsive three, two and one column grid', () => {
        const grid: HTMLElement = fixture.nativeElement.querySelector('.create-user-account-grid');
        const columns = (rule: CSSStyleRule) => rule.style.getPropertyValue('grid-template-columns').replaceAll(' ', '').replaceAll('0px', '0');
        expect(getComputedStyle(grid).display).toBe('grid');
        expect(componentRules(grid).map(columns)).toContain('repeat(3,minmax(0,1fr))');

        const mediaRules = Array.from(document.styleSheets).flatMap(sheet => Array.from(sheet.cssRules))
            .filter((rule): rule is CSSMediaRule => rule instanceof CSSMediaRule);
        for (const [width, expected] of [[900, 'repeat(2,minmax(0,1fr))'], [600, 'minmax(0,1fr)']] as const) {
            const matching = mediaRules.filter(rule => rule.media.mediaText.replaceAll(' ', '') === '(max-width:' + width + 'px)');
            expect(matching.some(rule => rulesFor(grid, rule.cssRules).some(style => columns(style) === expected))).toBe(true);
        }
    });

    it('places the submit action after the grid with a divider and no offset', () => {
        const action: HTMLElement = fixture.nativeElement.querySelector('.create-user-account-button');
        const grid: HTMLElement = fixture.nativeElement.querySelector('.create-user-account-grid');
        expect(grid.nextElementSibling).toBe(action);
        expect(action.querySelector('button[type="submit"]')).toBeTruthy();
        expect(getComputedStyle(action).display).toBe('flex');
        const styles = componentRules(action).map(rule => rule.style);
        expect(styles.some(style => style.getPropertyValue('border-block-start').includes('var(--p-content-border-color)'))).toBe(true);
        expect(styles.some(style => style.getPropertyValue('top') || style.getPropertyValue('position') === 'relative')).toBe(false);
    });

    it('uses a theme token for the accessible email error', () => {
        component.email.markAsTouched();
        fixture.detectChanges();
        const email: HTMLInputElement = fixture.nativeElement.querySelector('#email');
        const error: HTMLElement = fixture.nativeElement.querySelector('#email-error');
        expect(email.getAttribute('aria-invalid')).toBe('true');
        expect(email.getAttribute('aria-describedby')).toBe(error.id);
        expect(error.getAttribute('role')).toBe('alert');
        const colors = componentRules(error).map(rule => rule.style.getPropertyValue('color')).filter(Boolean);
        expect(colors).toContain('var(--p-message-error-color)');
        expect(colors.join(' ').toLowerCase()).not.toContain('#dc2626');
    });

    it('associates field labels with native inputs and PrimeNG selects', () => {
        const root: HTMLElement = fixture.nativeElement;
        for (const id of ['username', 'email', 'phoneNumber', 'fullEnName', 'fullArName', 'jobTitle']) {
            expect(root.querySelector('label[for="' + id + '"]')).toBeTruthy();
            expect(root.querySelector('input#' + id)).toBeTruthy();
        }
        for (const [id, label] of [['departmentId', 'department-label'], ['sectorId', 'sector-label'], ['countryId', 'country-label']]) {
            expect(root.querySelector('label#' + label)?.getAttribute('for')).toBe(id);
            expect(root.querySelector('p-select [aria-labelledby="' + label + '"]')).toBeTruthy();
        }
    });
});
