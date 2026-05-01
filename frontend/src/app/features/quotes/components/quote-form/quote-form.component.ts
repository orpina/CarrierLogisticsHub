import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { QuoteService } from '../../services/quote.service';
import { CarrierService } from '../../../carriers/services/carrier.service';
import { QuoteStore } from '../../stores/quote.store';
import { SnackbarService } from '@shared/services/snackbar.service';

@Component({
  selector: 'app-quote-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './quote-form.component.html',
  styleUrls: ['./quote-form.component.scss']
})
export class QuoteFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly quoteService = inject(QuoteService);
  private readonly carrierService = inject(CarrierService);
  private readonly quoteStore = inject(QuoteStore);
  private readonly router = inject(Router);
  private readonly snackbar = inject(SnackbarService);

  quoteForm: FormGroup = this.fb.group({
    carrierId: ['', [Validators.required]],
    originZipCode: ['', [Validators.required, Validators.pattern(/^\d{5}$/)]],
    destinationZipCode: ['', [Validators.required, Validators.pattern(/^\d{5}$/)]],
    weight: [0, [Validators.required, Validators.min(0.01)]]
  });

  readonly carriers = this.quoteStore.carriers;
  readonly estimatedCost = this.quoteStore.estimatedCost;
  readonly loading = this.quoteStore.loading;

  ngOnInit(): void {
    this.loadCarriers();
    this.setupFormSubscriptions();
  }

  private setupFormSubscriptions(): void {
    // Update carrier when carrierId changes
    this.quoteForm.get('carrierId')?.valueChanges.subscribe(carrierId => {
      const carrier = this.carriers().find(c => c.id === carrierId);
      this.quoteStore.setSelectedCarrier(carrier || null);
    });

    // Update weight when weight changes
    this.quoteForm.get('weight')?.valueChanges.subscribe(weight => {
      this.quoteStore.setWeight(weight || 0);
    });
  }

  loadCarriers(): void {
    this.quoteStore.setLoading(true);
    this.carrierService.getCarriers(1, 100).subscribe({
      next: (result) => {
        this.quoteStore.setCarriers(result.items);
        this.quoteStore.setLoading(false);
      },
      error: () => {
        // Error message is already shown by error.interceptor
        this.quoteStore.setLoading(false);
      }
    });
  }

  onSubmit(): void {
    if (this.quoteForm.valid) {
      this.quoteStore.setLoading(true);
      this.quoteService.createQuote(this.quoteForm.value).subscribe({
        next: (quote) => {
          this.snackbar.success(`Quote created successfully! Total cost: $${quote.totalCost.toFixed(2)}`);
          this.router.navigate(['/quotes']);
        },
        error: () => {
          // Error message is already shown by error.interceptor
          this.quoteStore.setLoading(false);
        }
      });
    }
  }

  onCancel(): void {
    this.router.navigate(['/quotes']);
  }
}
