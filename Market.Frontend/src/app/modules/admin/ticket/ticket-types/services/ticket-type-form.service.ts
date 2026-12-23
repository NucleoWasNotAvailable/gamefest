import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { GetTicketTypeByIdQueryDto } from '../../../../../api-services/ticket-types/ticket-types-api.model';
import { Validator } from '@angular/forms';
export interface TicketTypeForm {
  name: FormControl<string>;
  description: FormControl<string>;
  validDays: FormControl<number>;
  isEnabled: FormControl<boolean>;
}

@Injectable()
export class TicketTypeFormService {

  readonly nameMaxLength = 200;
  readonly descriptionMaxLength = 200;
  readonly minValidDays = 1;


  createTicketTypeForm(ticketType?: GetTicketTypeByIdQueryDto): FormGroup<TicketTypeForm> {
    return new FormGroup<TicketTypeForm>({
      name: new FormControl(ticketType?.name ?? '', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.nameMaxLength)] }),
      description: new FormControl(ticketType?.description ?? '', { nonNullable: true, validators:[Validators.maxLength(this.descriptionMaxLength)] }),
      validDays: new FormControl(ticketType?.validDays ?? this.minValidDays, { nonNullable: true, validators:[Validators.required, Validators.min(this.minValidDays)] }),
      isEnabled: new FormControl(ticketType?.isEnabled ?? true, { nonNullable: true }),
    });
  }
}
