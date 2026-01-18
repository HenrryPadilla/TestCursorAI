import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { FacturasComponent } from './components/facturas/facturas.component';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'facturas', component: FacturasComponent, canActivate: [authGuard] },
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: '**', redirectTo: '/login' }
];
