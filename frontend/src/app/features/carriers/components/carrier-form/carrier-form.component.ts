import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CarrierService } from '../../services/carrier.service';
import { CarrierStore } from '../../stores/carrier.store';
import { SnackbarService } from '@shared/services/snackbar.service';

@Component({
  selector: 'app-carrier-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './carrier-form.component.html',
  styleUrls: ['./carrier-form.component.scss']
})
export class CarrierFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly carrierService = inject(CarrierService);
  private readonly carrierStore = inject(CarrierStore);
  private readonly router = inject(Router);
  private readonly snackbar = inject(SnackbarService);

  readonly loading = this.carrierStore.loading;

  carrierForm: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    baseRate: [0, [Validators.required, Validators.min(0.01)]],
    isActive: [true]
  });

  onSubmit(): void {
    if (this.carrierForm.valid) {
      this.carrierStore.setLoading(true);
      this.carrierService.createCarrier(this.carrierForm.value).subscribe({
        next: (carrier) => {
          this.snackbar.success(`Carrier "${carrier.name}" created successfully!`);
          this.router.navigate(['/carriers']);
        },
        error: () => {
          // Error message is already shown by error.interceptor
          this.carrierStore.setLoading(false);
        }
      });
    } else {
      this.markFormGroupTouched(this.carrierForm);
    }
  }

  onCancel(): void {
    this.router.navigate(['/carriers']);
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  getErrorMessage(fieldName: string): string {
    const control = this.carrierForm.get(fieldName);
    if (control?.hasError('required')) {
      return `${fieldName.charAt(0).toUpperCase() + fieldName.slice(1)} is required`;
    }
    if (control?.hasError('minLength')) {
      return `${fieldName.charAt(0).toUpperCase() + fieldName.slice(1)} must be at least 2 characters`;
    }
    if (control?.hasError('min')) {
      return `${fieldName.charAt(0).toUpperCase() + fieldName.slice(1)} must be greater than 0`;
    }
    return '';
  }
}
