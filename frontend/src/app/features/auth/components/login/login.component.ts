import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '@core/services/auth.service';
import { AuthStore } from '@core/stores/auth.store';
import { SnackbarService } from '@shared/services/snackbar.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly authStore = inject(AuthStore);
  private readonly router = inject(Router);
  private readonly snackbar = inject(SnackbarService);

  loginForm: FormGroup = this.fb.group({
    username: ['', [Validators.required]],
    password: ['', [Validators.required]]
  });

  readonly loading = this.authStore.loading;
  readonly error = this.authStore.error;

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.authService.login(this.loginForm.value).subscribe({
        next: () => {
          this.snackbar.success('Login successful!');
          this.router.navigate(['/quotes']);
        },
        error: (error) => {
          const errorMessage = error.error?.message || error.message || 'Login failed. Please check your credentials.';
          this.snackbar.error(errorMessage);
        }
      });
    }
  }
}
