import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { ApiService } from '@core/services/api.service';
import { PaginatedResult, ApiResponse } from '@core/models';
import { Quote, CreateQuoteRequest } from '../models/quote.model';
import { HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class QuoteService {
  private readonly api = inject(ApiService);

  getQuotes(pageNumber: number = 1, pageSize: number = 20): Observable<PaginatedResult<Quote>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    return this.api.get<ApiResponse<PaginatedResult<Quote>>>('quotes', params)
      .pipe(map(response => response.data));
  }

  getQuote(id: string): Observable<Quote> {
    return this.api.get<ApiResponse<Quote>>(`quotes/${id}`)
      .pipe(map(response => response.data));
  }

  createQuote(request: CreateQuoteRequest): Observable<Quote> {
    return this.api.post<Quote>('quotes', request);
  }

  deleteQuote(id: string): Observable<void> {
    return this.api.delete<void>(`quotes/${id}`);
  }
}
