import { TicketData } from '@/core/business/model/ticket-data';
import { DEFAULT_QUERY_PARAMETERS } from '@/core/business/pagination/default-query-parameters';
import { QueryParameters } from '@/core/business/pagination/query-parameters';
import { TicketService } from '@/core/business/services/ticket.service';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { finalize } from 'rxjs';
import { DatePipe } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';

@Component({
  selector: 'app-get-all-tickets',
  imports: [TableModule, TranslatePipe, DatePipe],
  templateUrl: './get-all-tickets.html',
  styleUrl: './get-all-tickets.css',
})
export class GetAllTicketsComponent implements OnInit {
  private readonly ticketService = inject(TicketService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private pendingRequests = 0;

  tickets: TicketData[] = [];

  totalRecords = 0;
  rows = DEFAULT_QUERY_PARAMETERS.pageSize;
  first = 0;
  loading = false;

  ngOnInit(): void {
    this.onGetAll();
  }

  onPageChange(event: TableLazyLoadEvent): void {
    const pageSize = event.rows ?? this.rows;
    const pageNumber = Math.floor((event.first ?? 0) / pageSize) + 1;
    this.onGetAll(pageNumber, pageSize);
  }

  onGetAll(pageNumber = DEFAULT_QUERY_PARAMETERS.pageNumber, pageSize = this.rows): void {
    const queryParameters: QueryParameters = {
      ...DEFAULT_QUERY_PARAMETERS,
      pageNumber,
      pageSize,
    };
    this.pendingRequests++;
    this.loading = true;
    this.changeDetector.markForCheck();

    this.ticketService
      .getAllTickets(
        queryParameters,
      )
      .pipe(finalize(() => {
        this.pendingRequests--;
        this.loading = this.pendingRequests > 0;
        this.changeDetector.markForCheck();
      }))
      .subscribe({
        next: (response) => {
          const pagedResult = response?.data?.pagedResult;

          if (!pagedResult) {
            this.handleGetAllTicketError(
              new Error('Get all tickets response did not contain ticket data.')
            );

            return;
          }

          this.tickets = pagedResult.items;
          this.totalRecords = pagedResult.totalCount;
          this.rows = pagedResult.pageSize;
          this.first = (pagedResult.pageNumber - 1) * pagedResult.pageSize;

        },

        error: (error) => {
          this.handleGetAllTicketError(error);
        },
      });
  }

  private handleGetAllTicketError(error: unknown): void {
    console.error('get all tickets failed:', error);
  }
}
