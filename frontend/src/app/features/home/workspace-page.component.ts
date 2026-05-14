import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-workspace-page',
  imports: [CommonModule],
  template: `
    <div class="page" *ngIf="auth.user() as user">
      <header class="page-header">
        <div>
          <p class="eyebrow">Phase P1 workspace</p>
          <h2>{{ user.displayName }}</h2>
          <p>{{ user.tenantName }} · {{ user.personaType || 'persona not set' }}</p>
        </div>
      </header>

      <section class="card-grid">
        <article class="card">
          <h3>Tenant context</h3>
          <dl>
            <dt>Tenant code</dt>
            <dd>{{ user.tenantCode }}</dd>
            <dt>Schema</dt>
            <dd>{{ user.tenantSchemaName || 'not registered' }}</dd>
            <dt>User</dt>
            <dd>{{ user.userName }}</dd>
          </dl>
        </article>

        <article class="card">
          <h3>Roles</h3>
          <div class="chips">
            <span class="chip" *ngFor="let role of user.roles">{{ role }}</span>
          </div>
        </article>

        <article class="card">
          <h3>Permissions</h3>
          <div class="chips">
            <span class="chip" *ngFor="let permission of user.permissions">{{ permission }}</span>
          </div>
        </article>
      </section>
    </div>
  `,
  styleUrl: './workspace-page.component.css',
})
export class WorkspacePageComponent {
  readonly auth = inject(AuthService);
}
