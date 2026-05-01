import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { MainLayoutComponent } from './layout/main-layout.component';
import { LoginComponent } from './features/auth/components/login/login.component';
import { QuoteListComponent } from './features/quotes/components/quote-list/quote-list.component';
import { QuoteFormComponent } from './features/quotes/components/quote-form/quote-form.component';
import { CarrierListComponent } from './features/carriers/components/carrier-list/carrier-list.component';
import { CarrierFormComponent } from './features/carriers/components/carrier-form/carrier-form.component';
import { MonthlySummaryComponent } from './features/reports/components/monthly-summary/monthly-summary.component';

export const routes: Routes = [
  {
    path: 'auth/login',
    component: LoginComponent
  },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        redirectTo: 'quotes',
        pathMatch: 'full'
      },
      {
        path: 'quotes',
        component: QuoteListComponent
      },
      {
        path: 'quotes/new',
        component: QuoteFormComponent
      },
      {
        path: 'carriers',
        component: CarrierListComponent
      },
      {
        path: 'carriers/new',
        component: CarrierFormComponent
      },
      {
        path: 'reports',
        component: MonthlySummaryComponent
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'quotes'
  }
];
