import { Injectable, signal } from '@angular/core';
import { Carrier } from '../models/carrier.model';
import { PaginatedResult } from '@core/models';

@Injectable({
  providedIn: 'root'
})
export class CarrierStore {
  private readonly _carriers = signal<Carrier[]>([]);
  private readonly _loading = signal<boolean>(false);
  private readonly _error = signal<string | null>(null);
  private readonly _pagination = signal<Omit<PaginatedResult<Carrier>, 'items'> | null>(null);

  readonly carriers = this._carriers.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly error = this._error.asReadonly();
  readonly pagination = this._pagination.asReadonly();

  setCarriers(result: PaginatedResult<Carrier>): void {
    this._carriers.set(result.items);
    this._pagination.set({
      pageNumber: result.pageNumber,
      pageSize: result.pageSize,
      totalPages: result.totalPages,
      totalCount: result.totalCount,
      hasPreviousPage: result.hasPreviousPage,
      hasNextPage: result.hasNextPage
    });
  }

  setLoading(loading: boolean): void {
    this._loading.set(loading);
  }

  setError(error: string | null): void {
    this._error.set(error);
  }

  clear(): void {
    this._carriers.set([]);
    this._pagination.set(null);
    this._error.set(null);
  }
}
