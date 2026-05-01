import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReportService } from '../../services/report.service';
import { MonthlySummaryReport } from '../../models/report.model';

@Component({
  selector: 'app-monthly-summary',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './monthly-summary.component.html',
  styleUrls: ['./monthly-summary.component.scss']
})
export class MonthlySummaryComponent implements OnInit {
  private readonly reportService = inject(ReportService);

  reports: MonthlySummaryReport[] = [];
  loading = false;
  currentMonth: string = '';

  ngOnInit(): void {
    const now = new Date();
    this.currentMonth = now.toLocaleString('default', { month: 'long', year: 'numeric' });
    this.loadReport();
  }

  loadReport(): void {
    this.loading = true;
    this.reportService.getMonthlySummary().subscribe({
      next: (data) => {
        this.reports = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to load report:', error);
        this.loading = false;
      }
    });
  }

  getTotalCost(): number {
    return this.reports.reduce((sum, r) => sum + r.totalCost, 0);
  }

  getTotalQuotes(): number {
    return this.reports.reduce((sum, r) => sum + r.quoteCount, 0);
  }
}
