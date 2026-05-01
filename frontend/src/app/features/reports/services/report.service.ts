import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '@core/services/api.service';
import { MonthlySummaryReport } from '../models/report.model';
import { HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private readonly api = inject(ApiService);

  getMonthlySummary(year?: number, month?: number): Observable<MonthlySummaryReport[]> {
    let params = new HttpParams();
    if (year) params = params.set('year', year.toString());
    if (month) params = params.set('month', month.toString());

    return this.api.get<MonthlySummaryReport[]>('reports/summary', params);
  }
}
