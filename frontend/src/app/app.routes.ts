import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';
import { permissionGuard } from './core/permission.guard';
import { LoginPageComponent } from './features/auth/login-page.component';
import { RolesPageComponent } from './features/admin/roles-page.component';
import { UsersPageComponent } from './features/admin/users-page.component';
import { WorkspacePageComponent } from './features/home/workspace-page.component';
import { ShellComponent } from './features/layout/shell.component';
import { AdminDashboardComponent } from './features/admin/admin-dashboard.component';

export const routes: Routes = [
  {
    path: 'login',
    component: LoginPageComponent,
  },
  {
    path: '',
    component: ShellComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'workspace',
        component: WorkspacePageComponent,
      },
      {
        path: 'admin/dashboard',
        component: AdminDashboardComponent,
        canActivate: [permissionGuard],
        data: { permission: 'screen.admin.dashboard' },
      },
      {
        path: 'admin/users',
        component: UsersPageComponent,
        canActivate: [permissionGuard],
        data: { permission: 'screen.admin.users' },
      },
      {
        path: 'admin/roles',
        component: RolesPageComponent,
        canActivate: [permissionGuard],
        data: { permission: 'screen.admin.roles' },
      },
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'workspace',
      },
    ],
  },
  {
    path: '**',
    redirectTo: '',
  },
];
