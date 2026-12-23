import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { debounceTime, distinctUntilChanged, map } from 'rxjs';
import {
  ListTicketTypesQueryDto,
  ListTicketTypesRequest,
  TicketTypeSortBy,
} from '../../../../api-services/ticket-types/ticket-types-api.model';
import { TicketTypesApiService } from '../../../../api-services/ticket-types/ticket-types-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import {
  TicketTypeDialogData,
  TicketTypeUpsertComponent,
} from './ticket-type-upsert/ticket-type-upsert.component';

@Component({
  selector: 'app-ticket-types',
  standalone: false,
  templateUrl: './ticket-types.component.html',
  styleUrl: './ticket-types.component.scss',
})
export class TicketTypesComponent
  extends BaseListPagedComponent<ListTicketTypesQueryDto, ListTicketTypesRequest>
  implements OnInit
{
  private api = inject(TicketTypesApiService);
  private dialog = inject(MatDialog);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['name', 'description', 'validDays', 'isEnabled', 'actions'];

  readonly searchControl = new FormControl('', { nonNullable: true });
  /** null = all, true = enabled, false = disabled */
  readonly enabledControl = new FormControl<boolean | null>(null);

  constructor() {
    super();
    this.request = new ListTicketTypesRequest();
  }

  ngOnInit(): void {
    this.initList();

    // wait 400 ms after the last key, so we do not call the API for every letter
    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(400),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((search) => {
        this.request.search = search || null;
        this.loadFirstPage();
      });

    this.enabledControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((isEnabled) => {
        this.request.isEnabled = isEnabled;
        this.loadFirstPage();
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err)),
      });
  }

  /** Click on a column header: the backend sorts, we only send the column and the direction. */
  onSortChange(sort: Sort): void {
    this.request.sortBy = sort.active as TicketTypeSortBy;
    this.request.sortDescending = sort.direction === 'desc';
    this.loadFirstPage();
  }

  onCreate(): void {
    this.openDialog({}, 'TICKET_TYPES.MESSAGES.CREATED');
  }

  onEdit(ticketType: ListTicketTypesQueryDto): void {
    this.openDialog({ ticketTypeId: ticketType.id }, 'TICKET_TYPES.MESSAGES.UPDATED');
  }

  /** There is no separate enable/disable endpoint: update sends all fields, only isEnabled changes. */
  onToggleStatus(ticketType: ListTicketTypesQueryDto): void {
    const isEnabled = !ticketType.isEnabled;
    this.startLoading();

    this.api
      .update(ticketType.id, {
        name: ticketType.name,
        description: ticketType.description,
        validDays: ticketType.validDays,
        isEnabled,
      })
      .subscribe({
        next: () => {
          const key = isEnabled ? 'TICKET_TYPES.MESSAGES.ENABLED' : 'TICKET_TYPES.MESSAGES.DISABLED';
          this.toaster.success(this.translate.instant(key, { name: ticketType.name }));
          this.loadPagedData();
        },
        error: (err) => {
          this.toaster.error(getErrorMessage(err));
          this.loadPagedData();
        },
      });
  }

  onDelete(ticketType: ListTicketTypesQueryDto): void {
    this.dialogHelper.confirmDelete(ticketType.name).subscribe((result) => {
      if (result?.button === DialogButton.DELETE) {
        this.performDelete(ticketType);
      }
    });
  }

  private performDelete(ticketType: ListTicketTypesQueryDto): void {
    this.startLoading();

    this.api.delete(ticketType.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('TICKET_TYPES.MESSAGES.DELETED'));
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        this.toaster.error(getErrorMessage(err));
      },
    });
  }

  private openDialog(data: TicketTypeDialogData, successKey: string): void {
    this.dialog
      .open(TicketTypeUpsertComponent, { width: '500px', maxWidth: '90vw', data })
      .afterClosed()
      .subscribe((saved?: boolean) => {
        if (saved) {
          this.toaster.success(this.translate.instant(successKey));
          this.loadPagedData();
        }
      });
  }

  private loadFirstPage(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}
