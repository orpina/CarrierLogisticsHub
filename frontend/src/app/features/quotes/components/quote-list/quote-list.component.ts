import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { QuoteService } from '../../services/quote.service';
import { QuoteStore } from '../../stores/quote.store';

@Component({
  selector: 'app-quote-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './quote-list.component.html',
  styleUrls: ['./quote-list.component.scss']
})
export class QuoteListComponent implements OnInit {
  private readonly quoteService = inject(QuoteService);
  private readonly quoteStore = inject(QuoteStore);
  private readonly router = inject(Router);

  readonly quotes = this.quoteStore.quotes;
  readonly loading = this.quoteStore.loading;
  readonly pagination = this.quoteStore.pagination;

  ngOnInit(): void {
    this.loadQuotes(1);
  }

  loadQuotes(page: number): void {
    this.quoteStore.setLoading(true);
    this.quoteService.getQuotes(page, 20).subscribe({
      next: (result) => {
        this.quoteStore.setQuotes(result);
        this.quoteStore.setLoading(false);
      },
      error: () => {
        // Error message is already shown by error.interceptor
        this.quoteStore.setLoading(false);
      }
    });
  }

  createNewQuote(): void {
    this.router.navigate(['/quotes/new']);
  }

  deleteQuote(id: string, event: Event): void {
    event.stopPropagation();
    if (confirm('Are you sure you want to delete this quote?')) {
      this.quoteService.deleteQuote(id).subscribe({
        next: () => {
          const currentPage = this.pagination()?.pageNumber || 1;
          this.loadQuotes(currentPage);
        },
        error: () => {
          // Error message is already shown by error.interceptor
        }
      });
    }
  }

  onPageChange(page: number): void {
    this.loadQuotes(page);
  }
}
