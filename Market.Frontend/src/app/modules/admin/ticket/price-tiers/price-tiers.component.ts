import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import {
  ListPriceTiersQueryDto,
  ListPriceTiersRequest,
  PriceTierSortBy,
} from '../../../../api-services/price-tiers/price-tiers-api.model';
import { PriceTiersApiService } from '../../../../api-services/price-tiers/price-tiers-api.service';
import {
  ListTicketTypesQueryDto,
  ListTicketTypesRequest,
} from '../../../../api-services/ticket-types/ticket-types-api.model';
import { TicketTypesApiService } from '../../../../api-services/ticket-types/ticket-types-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import {
  PriceTierDialogData,
  PriceTierUpsertComponent,
} from './price-tier-upsert/price-tier-upsert.component';

@Component({
  selector: 'app-price-tiers',
  standalone: false,
  templateUrl: './price-tiers.component.html',
  // same look as the ticket types list, so both pages share one stylesheet
  styleUrl: '../ticket-types/ticket-types.component.scss',
})
export class PriceTiersComponent
  extends BaseListPagedComponent<ListPriceTiersQueryDto, ListPriceTiersRequest>
  implements OnInit
{
  private api = inject(PriceTiersApiService);
  private ticketTypesApi = inject(TicketTypesApiService);
  private dialog = inject(MatDialog);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['ticketType', 'name', 'validFrom', 'validTo', 'price', 'actions'];

  /** null = all ticket types */
  readonly ticketTypeControl = new FormControl<number | null>(null);

  /** Options for the filter and for the dropdown in the dialog. */
  ticketTypes: ListTicketTypesQueryDto[] = [];

  constructor() {
    super();
    this.request = new ListPriceTiersRequest();
  }

  ngOnInit(): void {
    this.initList();
    this.loadTicketTypes();

    this.ticketTypeControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((ticketTypeId) => {
        this.request.ticketTypeId = ticketTypeId;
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
    this.request.sortBy = sort.active as PriceTierSortBy;
    this.request.sortDescending = sort.direction === 'desc';
    this.loadFirstPage();
  }

  onCreate(): void {
    this.openDialog({ ticketTypes: this.ticketTypes }, 'PRICE_TIERS.MESSAGES.CREATED');
  }

  onEdit(priceTier: ListPriceTiersQueryDto): void {
    this.openDialog(
      { priceTierId: priceTier.id, ticketTypes: this.ticketTypes },
      'PRICE_TIERS.MESSAGES.UPDATED',
    );
  }

  onDelete(priceTier: ListPriceTiersQueryDto): void {
    this.dialogHelper.confirmDelete(priceTier.name).subscribe((result) => {
      if (result?.button === DialogButton.DELETE) {
        this.performDelete(priceTier);
      }
    });
  }

  private performDelete(priceTier: ListPriceTiersQueryDto): void {
    this.startLoading();

    this.api.delete(priceTier.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('PRICE_TIERS.MESSAGES.DELETED'));
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        this.toaster.error(getErrorMessage(err));
      },
    });
  }

  private openDialog(data: PriceTierDialogData, successKey: string): void {
    this.dialog
      .open(PriceTierUpsertComponent, { width: '500px', maxWidth: '90vw', data })
      .afterClosed()
      .subscribe((saved?: boolean) => {
        if (saved) {
          this.toaster.success(this.translate.instant(successKey));
          this.loadPagedData();
        }
      });
  }

  private loadTicketTypes(): void {
    const request = new ListTicketTypesRequest();
    request.paging = allItemsPaging;

    this.ticketTypesApi
      .list(request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => (this.ticketTypes = response.items),
        error: (err) => this.toaster.error(getErrorMessage(err)),
      });
  }

  private loadFirstPage(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}
