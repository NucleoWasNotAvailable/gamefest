import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/** Column names the backend accepts in SortBy (ListPriceTiersQueryHandler). */
export type PriceTierSortBy = 'validFrom' | 'name' | 'price';

export class ListPriceTiersRequest extends BasePagedQuery {
  /** null = price tiers of all ticket types */
  ticketTypeId?: number | null;
  sortBy: PriceTierSortBy = 'validFrom';
  sortDescending = false;
}

export interface ListPriceTiersQueryDto {
  id: number;
  ticketTypeId: number;
  ticketTypeName: string;
  name: string;
  /** Dates without time, format "2027-04-01" (DateOnly on the backend) */
  validFrom: string;
  validTo: string;
  price: number;
}

export type ListPriceTiersResponse = PageResult<ListPriceTiersQueryDto>;

export interface GetPriceTierByIdQueryDto {
  id: number;
  ticketTypeId: number;
  ticketTypeName: string;
  name: string;
  validFrom: string;
  validTo: string;
  price: number;
}

// === COMMANDS (WRITE) ===

export interface CreatePriceTierCommand {
  ticketTypeId: number;
  name: string;
  validFrom: string;
  validTo: string;
  price: number;
}

export interface UpdatePriceTierCommand {
  ticketTypeId: number;
  name: string;
  validFrom: string;
  validTo: string;
  price: number;
}
