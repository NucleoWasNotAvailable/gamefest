import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateTicketTypeCommand,
  GetTicketTypeByIdQueryDto,
  ListTicketTypesRequest,
  ListTicketTypesResponse,
  UpdateTicketTypeCommand,
} from './ticket-types-api.model';

@Injectable({ providedIn: 'root' })
export class TicketTypesApiService {
  private readonly baseUrl = `${environment.apiUrl}/TicketTypes`;
  private http = inject(HttpClient);

  list(request?: ListTicketTypesRequest): Observable<ListTicketTypesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListTicketTypesResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetTicketTypeByIdQueryDto> {
    return this.http.get<GetTicketTypeByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateTicketTypeCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateTicketTypeCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
