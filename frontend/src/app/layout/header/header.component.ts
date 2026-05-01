import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthStore } from '@core/stores/auth.store';
import { AuthService } from '@core/services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <header class="header">
      <div class="header-content">
        <div class="logo">
          <h1>Carrier Logistics Hub</h1>
        </div>
        <nav class="nav" *ngIf="isAuthenticated()">
          <a routerLink="/quotes" routerLinkActive="active">Quotes</a>
          <a routerLink="/carriers" routerLinkActive="active">Carriers</a>
          <a routerLink="/reports" routerLinkActive="active">Reports</a>
          <div class="user-menu">
            <span>{{ user()?.fullName }}</span>
            <button (click)="logout()">Logout</button>
          </div>
        </nav>
      </div>
    </header>
  `,
  styles: [`
    .header {
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
      padding: 1rem 0;
      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
    }

    .header-content {
      max-width: 1200px;
      margin: 0 auto;
      padding: 0 1rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }

    .logo h1 {
      margin: 0;
      font-size: 1.5rem;
    }

    .nav {
      display: flex;
      align-items: center;
      gap: 2rem;

      a {
        color: white;
        text-decoration: none;
        font-weight: 500;
        transition: opacity 0.3s;

        &:hover {
          opacity: 0.8;
        }

        &.active {
          border-bottom: 2px solid white;
        }
      }
    }

    .user-menu {
      display: flex;
      align-items: center;
      gap: 1rem;

      span {
        font-weight: 500;
      }

      button {
        padding: 0.5rem 1rem;
        background-color: rgba(255, 255, 255, 0.2);
        color: white;
        border: 1px solid white;
        border-radius: 4px;
        cursor: pointer;
        transition: background-color 0.3s;

        &:hover {
          background-color: rgba(255, 255, 255, 0.3);
        }
      }
    }
  `]
})
export class HeaderComponent {
  private readonly authStore = inject(AuthStore);
  private readonly authService = inject(AuthService);

  readonly isAuthenticated = this.authStore.isAuthenticated;
  readonly user = this.authStore.user;

  logout(): void {
    this.authService.logout();
  }
}
