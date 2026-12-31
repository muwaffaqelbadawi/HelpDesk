import type { Mock } from 'vitest';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { GetAllTicketsComponent } from './get-all-tickets';
import { of, Subject } from 'rxjs';
import { TicketService } from '@/core/business/services/ticket.service';
import { provideTranslateService } from '@ngx-translate/core';
import { QueryParameters } from '@/core/business/pagination/query-parameters';
import { DEFAULT_QUERY_PARAMETERS } from '@/core/business/pagination/default-query-parameters';

describe('GetAllTicketsComponent', () => {
    let getAllTickets: Mock;
    let component: GetAllTicketsComponent;
    let fixture: ComponentFixture<GetAllTicketsComponent>;

    const queryParameters: QueryParameters = {
        ...DEFAULT_QUERY_PARAMETERS,
    };

    const response = {
        message: "Tickets retrieved successfully.",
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
        getAllTickets = vi.fn().mockReturnValue(of(response));

        await TestBed.configureTestingModule({
            imports: [GetAllTicketsComponent],
            providers: [
                { provide: TicketService, useValue: { getAllTickets } },
                provideTranslateService(),
            ],
        }).compileComponents();

        fixture = TestBed.createComponent(GetAllTicketsComponent);
        component = fixture.componentInstance;
        await fixture.whenStable();
    });

    it('should create GetAllTickets component', () => {
        expect(component).toBeTruthy();
    });

    it('should create get all tickets', () => {
        component.onGetAll();

        expect(getAllTickets).toHaveBeenCalledTimes(1);

        expect(getAllTickets).toHaveBeenCalledWith(queryParameters);
    });

    it('should update pagination properties when tickets are retrieved', () => {
        component.onGetAll();

        expect(component.tickets).toEqual([]);
        expect(component.totalRecords).toBe(0);
        expect(component.rows).toBe(10);
        expect(component.first).toBe(0);
        expect(component.loading).toBe(false);
    });
    it('loads tickets on initialization without a fetch button', () => {
        fixture.detectChanges();
        expect(getAllTickets).toHaveBeenCalledTimes(1);
        expect(getAllTickets).toHaveBeenCalledWith(queryParameters);
        expect(fixture.nativeElement.querySelector('button[type="submit"]')).toBeNull();
    });

    it('requests the selected page from the ticket service', () => {
        component.onPageChange({ first: 20, rows: 10 });
        expect(getAllTickets).toHaveBeenCalledWith({ ...queryParameters, pageNumber: 3, pageSize: 10 });
    });
    it('clears the loading mask after an asynchronous response', () => {
        const request = new Subject<typeof response>();
        getAllTickets.mockReturnValue(request);
        fixture.detectChanges();
        expect(component.loading).toBe(true);
        expect(fixture.nativeElement.querySelector('.p-datatable-mask')).toBeTruthy();
        request.next(response);
        request.complete();
        fixture.detectChanges();
        expect(component.loading).toBe(false);
        expect(fixture.nativeElement.querySelector('.p-datatable-mask')).toBeNull();
    });

    it('clears loading when a request completes without a response', () => {
        const request = new Subject<typeof response>();
        getAllTickets.mockReturnValue(request);
        fixture.detectChanges();
        request.complete();
        fixture.detectChanges();
        expect(component.loading).toBe(false);
    });
});
