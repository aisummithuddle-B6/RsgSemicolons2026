import { CommonModule } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { ThemePickerComponent } from '../../shared/theme-picker.component';

interface NavItem {
  label: string;
  route: string;
  permission?: string;
}

@Component({
  selector: 'app-shell',
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet, ThemePickerComponent],
  template: `
    <div class="shell">
      <aside class="sidebar">
        <div class="brand">
          <h1>RMIS</h1>
          <p>Phase P1</p>
        </div>

        <div class="tenant-card" *ngIf="auth.user() as user">
          <strong>{{ user.tenantName }}</strong>
          <span>{{ user.displayName }}</span>
          <small>{{ user.personaType || 'persona not set' }}</small>
        </div>

        <nav class="nav">
          <a
            *ngFor="let item of visibleNavItems()"
            [routerLink]="item.route"
            routerLinkActive="active"
            class="nav-link">
            {{ item.label }}
          </a>
        </nav>

        <app-theme-picker />

        <button type="button" class="logout" (click)="logout()">Sign out</button>
      </aside>

      <main class="content">
        <router-outlet />
      </main>
    </div>
  `,
  styleUrl: './shell.component.css',
})
export class ShellComponent {
  private readonly router = inject(Router);
  readonly auth = inject(AuthService);

  private readonly navItems: NavItem[] = [
    { label: 'Workspace', route: '/workspace' },
    { label: 'Admin Dashboard', route: '/admin/dashboard', permission: 'screen.admin.dashboard' },
    { label: 'Users', route: '/admin/users', permission: 'screen.admin.users' },
    { label: 'Roles', route: '/admin/roles', permission: 'screen.admin.roles' },
  ];

  readonly visibleNavItems = computed(() =>
    this.navItems.filter((item) => !item.permission || this.auth.hasPermission(item.permission)),
  );

  logout(): void {
    this.auth.logout();
    void this.router.navigate(['/login']);
  }
}
