import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { CarrierService } from '../../services/carrier.service';
import { CarrierStore } from '../../stores/carrier.store';
import { SnackbarService } from '@shared/services/snackbar.service';

@Component({
  selector: 'app-carrier-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './carrier-list.component.html',
  styleUrls: ['./carrier-list.component.scss']
})
export class CarrierListComponent implements OnInit {
  private readonly carrierService = inject(CarrierService);
  private readonly carrierStore = inject(CarrierStore);
  private readonly router = inject(Router);
  private readonly snackbar = inject(SnackbarService);

  readonly carriers = this.carrierStore.carriers;
  readonly loading = this.carrierStore.loading;
  readonly pagination = this.carrierStore.pagination;

  ngOnInit(): void {
    this.loadCarriers(1);
  }

  loadCarriers(page: number): void {
    this.carrierStore.setLoading(true);
    this.carrierService.getCarriers(page, 20).subscribe({
      next: (result) => {
        this.carrierStore.setCarriers(result);
        this.carrierStore.setLoading(false);
      },
      error: () => {
        // Error message is already shown by error.interceptor
        this.carrierStore.setLoading(false);
      }
    });
  }

  createNewCarrier(): void {
    this.router.navigate(['/carriers/new']);
  }

  deleteCarrier(id: string, event: Event): void {
    event.stopPropagation();
    if (confirm('Are you sure you want to delete this carrier?')) {
      this.carrierService.deleteCarrier(id).subscribe({
        next: () => {
          this.snackbar.success('Carrier deleted successfully');
          const currentPage = this.pagination()?.pageNumber || 1;
          this.loadCarriers(currentPage);
        },
        error: () => {
          // Error message is already shown by error.interceptor
        }
      });
    }
  }

  onPageChange(page: number): void {
    this.loadCarriers(page);
  }
}
