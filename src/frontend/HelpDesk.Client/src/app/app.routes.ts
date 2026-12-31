import { Routes } from '@angular/router';
import { authGuard } from './core/auth/guards/auth-guard';
import { guestGuard } from './core/auth/guards/guest.guard';

export const routes: Routes = [
  // Public authentication routes
  {
    path: 'auth',
    children: [
      {
        path: 'login',
        canActivate: [guestGuard],
        loadComponent: () =>
          import('./features/auth/login/login')
            .then((m) => m.LoginComponent),
      },
      {
        path: 'change-password',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/auth/change-password/change-password')
            .then((m) => m.ChangePasswordComponent),
      },
      {
        path: 'logout',
        loadComponent: () => import('./features/auth/logout/logout')
          .then((m) => m.LogoutComponent),
      },
      {
        path: 'revoke-token',
        loadComponent: () =>
          import('./features/auth/revoke-token/revoke-token')
            .then((m) => m.RevokeTokenComponent),
      },
      {
        path: 'refresh-token',
        loadComponent: () =>
          import('./features/auth/refresh-token/refresh-token')
            .then((m) => m.RefreshTokenComponent),
      },
      {
        path: 'forgot-password',
        loadComponent: () =>
          import('./features/auth/forgot-password/forgot-password')
            .then((m) => m.ForgotPasswordComponent),
      },
      {
        path: 'reset-password',
        loadComponent: () =>
          import('./features/auth/reset-password/reset-password')
            .then((m) => m.ResetPasswordComponent),
      },
    ]
  },

  // Authenticated application layout
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./components/layout/main-layout')
        .then((m) => m.MainLayoutComponent),
    children: [
      {
        path: 'home',
        loadComponent: () => import('./components/home/home')
          .then((m) => m.AppHomeComponent),
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./components/dashboard/dashboard')
            .then((m) => m.AppDashboardComponent),
      },
      {
        path: 'admin/users',
        loadComponent: () =>
          import('./features/users/get-all/get-all-users')
            .then((m) => m.GetAllUsersComponent),
      },
      {
        path: 'admin/users/create',
        loadComponent: () =>
          import('./features/users/create/create-user-account')
            .then((m) => m.CreateUserAccountComponent),
      },
      {
        path: 'admin/users/:id',
        loadComponent: () =>
          import('./features/users/get-by-id/get-by-id-user').then(
            (m) => m.GetByIdUserComponent),
      },
      {
        path: 'admin/users/:id/update',
        loadComponent: () =>
          import('./features/users/update/update-user-account')
            .then((m) => m.UpdateUserAccountComponent),
      },
      {
        path: 'admin/users/:id/delete',
        loadComponent: () =>
          import('./features/users/delete/delete-user-account')
            .then((m) => m.DeleteUserAccountComponent),
      },
      {
        path: 'admin/tickets',
        loadComponent: () =>
          import('./features/tickets/get-all/get-all-tickets')
            .then((m) => m.GetAllTicketsComponent),
      },
      {
        path: 'admin/tickets/create',
        loadComponent: () =>
          import('./features/tickets/create/create-ticket').then((m) => m.CreateTicketComponent),
      },
      {
        path: 'admin/tickets/:id',
        loadComponent: () =>
          import('./features/tickets/get-by-id/get-by-id-ticket')
            .then((m) => m.GetByIdTicketComponent),
      },
      {
        path: 'tickets',
        loadComponent: () =>
          import('./features/tickets/get-my/get-my-tickets').then(
            (m) => m.GetMyTicketsComponent),
      },
      {
        path: 'admin/tickets/:id/assign',
        loadComponent: () =>
          import('./features/tickets/assign/assign-ticket')
            .then((m) => m.AssignTicketComponent),
      },
      {
        path: 'tickets/:id/update',
        loadComponent: () =>
          import('./features/tickets/update/update-ticket')
            .then((m) => m.UpdateTicketComponent),
      },
      {
        path: 'tickets/:id/delete',
        loadComponent: () =>
          import('./features/tickets/delete/delete-ticket')
            .then((m) => m.DeleteTicketComponent),
      },
    ],
  },
];
