import { Injectable } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { GetPriceTierByIdQueryDto } from '../../../../../api-services/price-tiers/price-tiers-api.model';

export interface PriceTierForm {
  ticketTypeId: FormControl<number | null>;
  name: FormControl<string>;
  validFrom: FormControl<string>;
  validTo: FormControl<string>;
  price: FormControl<number | null>;
}

/** Compares two fields, so it belongs to the whole form: "valid from" must not be after "valid to". */
export function periodOrder(form: AbstractControl): ValidationErrors | null {
  const validFrom: string = form.get('validFrom')?.value;
  const validTo: string = form.get('validTo')?.value;

  if (validFrom && validTo && validFrom > validTo) {
    return { periodOrder: true };
  }
  return null;
}

@Injectable()
export class PriceTierFormService {
  readonly nameMaxLength = 200;
  readonly minPrice = 0.01;

  createPriceTierForm(priceTier?: GetPriceTierByIdQueryDto): FormGroup<PriceTierForm> {
    return new FormGroup<PriceTierForm>(
      {
        ticketTypeId: new FormControl(priceTier?.ticketTypeId ?? null, { validators: [Validators.required] }),
        name: new FormControl(priceTier?.name ?? '', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.nameMaxLength)] }),
        validFrom: new FormControl(priceTier?.validFrom ?? '', { nonNullable: true, validators: [Validators.required] }),
        validTo: new FormControl(priceTier?.validTo ?? '', { nonNullable: true, validators: [Validators.required] }),
        price: new FormControl(priceTier?.price ?? null, { validators: [Validators.required, Validators.min(this.minPrice)] }),
      },
      { validators: periodOrder },
    );
  }
}
