import type { Mock } from 'vitest';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GetAllUsersComponent } from './get-all-users';
import { QueryParameters } from '@/core/business/pagination/query-parameters';
import { DEFAULT_QUERY_PARAMETERS } from '@/core/business/pagination/default-query-parameters';
import { of, Subject } from 'rxjs';
import { UserService } from '@/core/business/services/user.service';
import { provideTranslateService } from '@ngx-translate/core';

describe('GetAllUsersComponent', () => {
    let getAllUsers: Mock;
    let component: GetAllUsersComponent;
    let fixture: ComponentFixture<GetAllUsersComponent>;

    const queryParameters: QueryParameters = {
        ...DEFAULT_QUERY_PARAMETERS,
    };

    const response = {
        message: "Users retrieved successfully.",
        time: "2026-10-22T03:21:33.7835632+00:00",
        data: {
            pagedResult: {
                items: [],
                pageNumber: queryParameters.pageNumber,
                pageSize: queryParameters.pageSize,
                totalCount: 0,
                totalPages: 0
            }
        }
    };

    beforeEach(async () => {
        getAllUsers = vi.fn().mockReturnValue(of(response));

        await TestBed.configureTestingModule({
            imports: [GetAllUsersComponent],
            providers: [
                { provide: UserService, useValue: { getAllUsers } },
                provideTranslateService(),
            ],
        }).compileComponents();

        fixture = TestBed.createComponent(GetAllUsersComponent);
        component = fixture.componentInstance;
        await fixture.whenStable();
    });

    it('should create GetAllUsers Component', () => {
        expect(component).toBeTruthy();
    });



    it('loads users on initialization and displays their account details', () => {
        getAllUsers.mockReturnValue(of({
            ...response,
            data: { pagedResult: { ...response.data.pagedResult, items: [
                { userName: 'alex', email: 'alex@example.com', roles: ['Admin'] },
            ], totalCount: 1 } },
        }));
        fixture.detectChanges();
        expect(getAllUsers).toHaveBeenCalledOnce();
        expect(getAllUsers).toHaveBeenCalledWith(queryParameters);
        const table: HTMLElement = fixture.nativeElement.querySelector('.users-table');
        expect(table.textContent).toContain('alex@example.com');
        expect(table.textContent).toContain('Admin');
        expect(fixture.nativeElement.querySelector('.get-all-users-button')).toBeNull();
    });

    it('requests the selected page', () => {
        component.onPageChange({ first: 20, rows: 10 });
        expect(getAllUsers).toHaveBeenCalledWith({ ...queryParameters, pageNumber: 3, pageSize: 10 });
    });

    it('clears loading after an asynchronous response', () => {
        const request = new Subject<typeof response>();
        getAllUsers.mockReturnValue(request);
        fixture.detectChanges();
        expect(component.loading).toBe(true);
        expect(fixture.nativeElement.querySelector('.p-datatable-mask')).toBeTruthy();
        request.next(response);
        request.complete();
        fixture.detectChanges();
        expect(component.loading).toBe(false);
        expect(fixture.nativeElement.querySelector('.p-datatable-mask')).toBeNull();
    });

    it('unsubscribes when the component is destroyed', () => {
        const request = new Subject<typeof response>();
        getAllUsers.mockReturnValue(request);
        fixture.detectChanges();
        expect(request.observed).toBe(true);
        fixture.destroy();
        expect(request.observed).toBe(false);
    });
});
