import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SnackbarService } from '@shared/services/snackbar.service';

@Component({
  selector: 'app-snackbar',
  standalone: true,
  imports: [CommonModule],
  template: `
    @if (message()) {
      <div 
        class="snackbar"
        [class.success]="message()?.type === 'success'"
        [class.error]="message()?.type === 'error'"
        [class.info]="message()?.type === 'info'"
        [class.warning]="message()?.type === 'warning'"
        (click)="snackbarService.dismiss()">
        <span class="message">{{ message()?.message }}</span>
        <button class="close-btn" (click)="snackbarService.dismiss()">&times;</button>
      </div>
    }
  `,
  styles: [`
    .snackbar {
      position: fixed;
      bottom: 24px;
      left: 50%;
      transform: translateX(-50%);
      min-width: 300px;
      max-width: 500px;
      padding: 16px 24px;
      border-radius: 8px;
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 12px;
      animation: slideUp 0.3s ease-out;
      cursor: pointer;
      z-index: 10000;
      color: white;
      font-weight: 500;
    }

    @keyframes slideUp {
      from {
        bottom: -100px;
        opacity: 0;
      }
      to {
        bottom: 24px;
        opacity: 1;
      }
    }

    .snackbar.success {
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    }

    .snackbar.error {
      background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
    }

    .snackbar.info {
      background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
    }

    .snackbar.warning {
      background: linear-gradient(135deg, #fa709a 0%, #fee140 100%);
      color: #333;
    }

    .message {
      flex: 1;
    }

    .close-btn {
      background: none;
      border: none;
      color: inherit;
      font-size: 24px;
      cursor: pointer;
      padding: 0;
      width: 24px;
      height: 24px;
      display: flex;
      align-items: center;
      justify-content: center;
      opacity: 0.8;
      transition: opacity 0.2s;
    }

    .close-btn:hover {
      opacity: 1;
    }
  `]
})
export class SnackbarComponent {
  readonly snackbarService = inject(SnackbarService);
  readonly message = this.snackbarService.message;
}
