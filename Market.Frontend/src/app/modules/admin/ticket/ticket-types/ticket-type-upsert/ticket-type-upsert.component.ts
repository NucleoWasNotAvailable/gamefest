import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Observable } from 'rxjs';
import { CreateTicketTypeCommand } from '../../../../../api-services/ticket-types/ticket-types-api.model';
import { TicketTypesApiService } from '../../../../../api-services/ticket-types/ticket-types-api.service';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { getErrorMessage } from '../../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { TicketTypeForm, TicketTypeFormService } from '../services/ticket-type-form.service';

/** What the list sends when it opens the dialog (no id = create). */
export interface TicketTypeDialogData {
  ticketTypeId?: number;
}

@Component({
  selector: 'app-ticket-type-upsert',
  standalone: false,
  templateUrl: './ticket-type-upsert.component.html',
  styleUrl: './ticket-type-upsert.component.scss',
  providers: [TicketTypeFormService],
})
export class TicketTypeUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<TicketTypeUpsertComponent>);
  private data = inject<TicketTypeDialogData>(MAT_DIALOG_DATA);
  private api = inject(TicketTypesApiService);
  private toaster = inject(ToasterService);
  private destroyRef = inject(DestroyRef);
  protected formService = inject(TicketTypeFormService);

  readonly isEditMode = this.data.ticketTypeId !== undefined;
  form?: FormGroup<TicketTypeForm>;
  isLoading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
    if (this.data.ticketTypeId !== undefined) {
      this.loadTicketType(this.data.ticketTypeId);
    } else {
      this.form = this.formService.createTicketTypeForm();
    }
  }

  private loadTicketType(id: number): void {
    this.isLoading = true;

    this.api
      .getById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (ticketType) => {
          this.form = this.formService.createTicketTypeForm(ticketType);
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

  private save(form: FormGroup<TicketTypeForm>): void {
    this.isLoading = true;
    this.errorMessage = null;

    const value = form.getRawValue();
    const command: CreateTicketTypeCommand = {
      name: value.name.trim(),
      description: value.description.trim() || null,
      validDays: value.validDays,
      isEnabled: value.isEnabled,
    };

    const request: Observable<unknown> =
      this.data.ticketTypeId !== undefined
        ? this.api.update(this.data.ticketTypeId, command)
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
