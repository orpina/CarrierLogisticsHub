import { Injectable, signal } from '@angular/core';

export interface SnackbarMessage {
  message: string;
  type: 'success' | 'error' | 'info' | 'warning';
  duration?: number;
}

@Injectable({
  providedIn: 'root'
})
export class SnackbarService {
  private readonly _message = signal<SnackbarMessage | null>(null);
  readonly message = this._message.asReadonly();

  show(message: string, type: SnackbarMessage['type'] = 'info', duration: number = 3000): void {
    this._message.set({ message, type, duration });

    // Auto-dismiss after duration
    setTimeout(() => {
      this.dismiss();
    }, duration);
  }

  success(message: string, duration: number = 3000): void {
    this.show(message, 'success', duration);
  }

  error(message: string, duration: number = 4000): void {
    this.show(message, 'error', duration);
  }

  info(message: string, duration: number = 3000): void {
    this.show(message, 'info', duration);
  }

  warning(message: string, duration: number = 3000): void {
    this.show(message, 'warning', duration);
  }

  dismiss(): void {
    this._message.set(null);
  }
}
