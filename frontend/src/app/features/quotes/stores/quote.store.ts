import { Injectable, signal, computed } from '@angular/core';
import { Quote } from '../models/quote.model';
import { Carrier } from '../../carriers/models/carrier.model';
import { PaginatedResult } from '@core/models';

@Injectable({
  providedIn: 'root'
})
export class QuoteStore {
  private readonly _quotes = signal<Quote[]>([]);
  private readonly _carriers = signal<Carrier[]>([]);
  private readonly _selectedCarrier = signal<Carrier | null>(null);
  private readonly _weight = signal<number>(0);
  private readonly _loading = signal<boolean>(false);
  private readonly _error = signal<string | null>(null);
  private readonly _pagination = signal<Omit<PaginatedResult<Quote>, 'items'> | null>(null);

  readonly quotes = this._quotes.asReadonly();
  readonly carriers = this._carriers.asReadonly();
  readonly selectedCarrier = this._selectedCarrier.asReadonly();
  readonly weight = this._weight.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly error = this._error.asReadonly();
  readonly pagination = this._pagination.asReadonly();

  // Computed signal for real-time cost calculation
  readonly estimatedCost = computed(() => {
    const carrier = this._selectedCarrier();
    const weight = this._weight();
    if (!carrier || weight <= 0) return 0;
    return Math.round(carrier.baseRate * weight * 100) / 100;
  });

  setQuotes(result: PaginatedResult<Quote>): void {
    this._quotes.set(result.items);
    this._pagination.set({
      pageNumber: result.pageNumber,
      pageSize: result.pageSize,
      totalPages: result.totalPages,
      totalCount: result.totalCount,
      hasPreviousPage: result.hasPreviousPage,
      hasNextPage: result.hasNextPage
    });
  }

  setCarriers(carriers: Carrier[]): void {
    this._carriers.set(carriers);
  }

  setSelectedCarrier(carrier: Carrier | null): void {
    this._selectedCarrier.set(carrier);
  }

  setWeight(weight: number): void {
    this._weight.set(weight);
  }

  setLoading(loading: boolean): void {
    this._loading.set(loading);
  }

  setError(error: string | null): void {
    this._error.set(error);
  }

  clear(): void {
    this._quotes.set([]);
    this._selectedCarrier.set(null);
    this._weight.set(0);
    this._pagination.set(null);
    this._error.set(null);
  }
}
