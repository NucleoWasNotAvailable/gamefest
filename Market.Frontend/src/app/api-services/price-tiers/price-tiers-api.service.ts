import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreatePriceTierCommand,
  GetPriceTierByIdQueryDto,
  ListPriceTiersRequest,
  ListPriceTiersResponse,
  UpdatePriceTierCommand,
} from './price-tiers-api.model';

@Injectable({ providedIn: 'root' })
export class PriceTiersApiService {
  private readonly baseUrl = `${environment.apiUrl}/PriceTiers`;
  private http = inject(HttpClient);

  list(request?: ListPriceTiersRequest): Observable<ListPriceTiersResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListPriceTiersResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetPriceTierByIdQueryDto> {
    return this.http.get<GetPriceTierByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreatePriceTierCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdatePriceTierCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
