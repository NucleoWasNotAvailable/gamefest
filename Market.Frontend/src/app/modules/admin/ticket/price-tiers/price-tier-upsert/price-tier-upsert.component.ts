import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Observable } from 'rxjs';
import { CreatePriceTierCommand } from '../../../../../api-services/price-tiers/price-tiers-api.model';
import { PriceTiersApiService } from '../../../../../api-services/price-tiers/price-tiers-api.service';
import { ListTicketTypesQueryDto } from '../../../../../api-services/ticket-types/ticket-types-api.model';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { CrossFieldErrorStateMatcher } from '../../../../../core/forms/validators';
import { getErrorMessage } from '../../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { PriceTierForm, PriceTierFormService } from '../services/price-tier-form.service';

/** What the list sends when it opens the dialog (no id = create). */
export interface PriceTierDialogData {
  priceTierId?: number;
  /** Options for the ticket type dropdown (already loaded by the list) */
  ticketTypes: ListTicketTypesQueryDto[];
}

@Component({
  selector: 'app-price-tier-upsert',
  standalone: false,
  templateUrl: './price-tier-upsert.component.html',
  styleUrls: [
    '../../ticket-types/ticket-type-upsert/ticket-type-upsert.component.scss',
    './price-tier-upsert.component.scss',
  ],
  providers: [PriceTierFormService],
})
export class PriceTierUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<PriceTierUpsertComponent>);
  private data = inject<PriceTierDialogData>(MAT_DIALOG_DATA);
  private api = inject(PriceTiersApiService);
  private toaster = inject(ToasterService);
  private destroyRef = inject(DestroyRef);
  protected formService = inject(PriceTierFormService);

  readonly isEditMode = this.data.priceTierId !== undefined;
  readonly ticketTypes = this.data.ticketTypes;
  /** The periodOrder error is on the whole form; this shows it under the "valid to" field. */
  readonly periodOrderMatcher = new CrossFieldErrorStateMatcher('periodOrder');
  form?: FormGroup<PriceTierForm>;
  isLoading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
    if (this.data.priceTierId !== undefined) {
      this.loadPriceTier(this.data.priceTierId);
    } else {
      this.form = this.formService.createPriceTierForm();
    }
  }

  private loadPriceTier(id: number): void {
    this.isLoading = true;

    this.api
      .getById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (priceTier) => {
          this.form = this.formService.createPriceTierForm(priceTier);
          this.isLoading = false;
        },
        error: (err) => {
          this.toaster.error(getErrorMessage(err));
          this.dialogRef.close(false);
        },
      });
  }

  onSubmit(): void {
    if (!this.form || this.isLoading) return;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.save(this.form);
  }

  private save(form: FormGroup<PriceTierForm>): void {
    this.isLoading = true;
    this.errorMessage = null;

    const value = form.getRawValue();
    const command: CreatePriceTierCommand = {
      ticketTypeId: value.ticketTypeId!,
      name: value.name.trim(),
      validFrom: value.validFrom,
      validTo: value.validTo,
      price: value.price!,
    };

    const request: Observable<unknown> =
      this.data.priceTierId !== undefined
        ? this.api.update(this.data.priceTierId, command)
        : this.api.create(command);

    request.subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
