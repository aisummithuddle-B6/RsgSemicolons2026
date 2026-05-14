import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { AdminService } from '../../core/admin.service';

@Component({
  selector: 'app-admin-dashboard',
  imports: [CommonModule],
  template: `
    <div class="page" *ngIf="dashboard() as dashboard">
      <header class="page-header">
        <p class="eyebrow">Admin dashboard</p>
        <h2>{{ dashboard.tenantName }}</h2>
        <p>Phase P1 tenant governance and access-control summary.</p>
      </header>

      <section class="stats">
        <article class="stat-card">
          <span>Users</span>
          <strong>{{ dashboard.userCount }}</strong>
        </article>
        <article class="stat-card">
          <span>Roles</span>
          <strong>{{ dashboard.roleCount }}</strong>
        </article>
        <article class="stat-card">
          <span>Permissions</span>
          <strong>{{ dashboard.permissionCount }}</strong>
        </article>
        <article class="stat-card">
          <span>Registered Schemas</span>
          <strong>{{ dashboard.registeredSchemaCount }}</strong>
        </article>
      </section>

      <section class="details-card">
        <h3>Tenant isolation posture</h3>
        <dl>
          <dt>Tenant code</dt>
          <dd>{{ dashboard.tenantCode }}</dd>
          <dt>Primary schema</dt>
          <dd>{{ dashboard.tenantSchemaName }}</dd>
          <dt>Scope</dt>
          <dd>JWT-authenticated user and role administration with tenant-aware access control</dd>
        </dl>
      </section>
    </div>
  `,
  styleUrl: './admin-dashboard.component.css',
})
export class AdminDashboardComponent {
  private readonly adminService = inject(AdminService);
  readonly dashboard = toSignal(this.adminService.getDashboard());
}
