import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/** Column names the backend accepts in SortBy (ListTicketTypesQueryHandler). */
export type TicketTypeSortBy = 'name' | 'validDays';

export class ListTicketTypesRequest extends BasePagedQuery {
  search?: string | null;
  /** null = all, true = enabled, false = disabled */
  isEnabled?: boolean | null;
  sortBy: TicketTypeSortBy = 'name';
  sortDescending = false;
}

export interface ListTicketTypesQueryDto {
  id: number;
  name: string;
  description: string | null;
  isEnabled: boolean;
  validDays: number;
}

export type ListTicketTypesResponse = PageResult<ListTicketTypesQueryDto>;

export interface GetTicketTypeByIdQueryDto {
  id: number;
  name: string;
  description: string | null;
  isEnabled: boolean;
  validDays: number;
}

// === COMMANDS (WRITE) ===

export interface CreateTicketTypeCommand {
  name: string;
  description: string | null;
  isEnabled: boolean;
  validDays: number;
}

export interface UpdateTicketTypeCommand {
  name: string;
  description: string | null;
  isEnabled: boolean;
  validDays: number;
}
