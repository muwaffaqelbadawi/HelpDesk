import { UserAccountData } from '@/core/business/model/user-account-data';
import { DEFAULT_QUERY_PARAMETERS } from '@/core/business/pagination/default-query-parameters';
import { QueryParameters } from '@/core/business/pagination/query-parameters';
import { UserService } from '@/core/business/services/user.service';
import { ChangeDetectorRef, Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslatePipe } from '@ngx-translate/core';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-get-all-users',
  imports: [TableModule, TranslatePipe],
  templateUrl: './get-all-users.html',
  styleUrl: './get-all-users.css',
})
export class GetAllUsersComponent implements OnInit {
  private readonly userService = inject(UserService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private readonly destroyRef = inject(DestroyRef);
  private pendingRequests = 0;

  users: UserAccountData[] = [];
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

    this.userService.getAllUsers(queryParameters).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => {
        this.pendingRequests--;
        this.loading = this.pendingRequests > 0;
        this.changeDetector.markForCheck();
      }),
    ).subscribe({
      next: (response) => {
        const pagedResult = response?.data?.pagedResult;
        if (!pagedResult) {
          this.handleGetAllUserError(new Error('Get all users response did not contain user data.'));
          return;
        }

        this.users = pagedResult.items;
        this.totalRecords = pagedResult.totalCount;
        this.rows = pagedResult.pageSize;
        this.first = (pagedResult.pageNumber - 1) * pagedResult.pageSize;
      },
      error: (error) => this.handleGetAllUserError(error),
    });
  }

  private handleGetAllUserError(error: unknown): void {
    console.error('get all users failed:', error);
  }
}
