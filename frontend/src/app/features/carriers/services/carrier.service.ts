import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { ApiService } from '@core/services/api.service';
import { PaginatedResult, ApiResponse } from '@core/models';
import { Carrier, CreateCarrierRequest } from '../models/carrier.model';
import { HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class CarrierService {
  private readonly api = inject(ApiService);

  getCarriers(pageNumber: number = 1, pageSize: number = 20): Observable<PaginatedResult<Carrier>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    return this.api.get<ApiResponse<PaginatedResult<Carrier>>>('Carriers', params)
      .pipe(map(response => response.data));
  }

  getCarrier(id: string): Observable<Carrier> {
    return this.api.get<ApiResponse<Carrier>>(`Carriers/${id}`)
      .pipe(map(response => response.data));
  }

  createCarrier(request: CreateCarrierRequest): Observable<Carrier> {
    return this.api.post<Carrier>('Carriers', request);
  }

  deleteCarrier(id: string): Observable<void> {
    return this.api.delete<void>(`Carriers/${id}`);
  }
}
