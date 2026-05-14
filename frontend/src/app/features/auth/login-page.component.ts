import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { ThemePickerComponent } from '../../shared/theme-picker.component';

@Component({
  selector: 'app-login-page',
  imports: [CommonModule, ReactiveFormsModule, ThemePickerComponent],
  template: `
    <div class="login-page">
      <section class="hero">
        <div class="hero-text">
          <p class="eyebrow">Risk Management Information System</p>
          <h1>Phase P1 platform security and tenant isolation</h1>
          <p>
            This build includes JWT authentication, tenant-aware access control, custom roles and
            permissions, and admin user and role management.
          </p>
        </div>

        <div class="demo-box">
          <h2>Demo credentials</h2>
          <ul>
            <li><strong>Tenant</strong>: DEMO</li>
            <li><strong>Admin</strong>: admin / P@ssw0rd!</li>
            <li><strong>Operations</strong>: opslead / P@ssw0rd!</li>
            <li><strong>Support</strong>: support1 / P@ssw0rd!</li>
          </ul>
        </div>
      </section>

      <form class="login-card" [formGroup]="form" (ngSubmit)="submit()">
        <app-theme-picker />
        <h2>Sign in</h2>

        <label>
          <span>Tenant code</span>
          <input type="text" formControlName="tenantCode" />
        </label>

        <label>
          <span>User name</span>
          <input type="text" formControlName="userName" />
        </label>

        <label>
          <span>Password</span>
          <input type="password" formControlName="password" />
        </label>

        <p class="error" *ngIf="errorMessage()">{{ errorMessage() }}</p>

        <button type="submit" [disabled]="form.invalid || isSubmitting()">
          {{ isSubmitting() ? 'Signing in...' : 'Sign in' }}
        </button>
      </form>
    </div>
  `,
  styleUrl: './login-page.component.css',
})
export class LoginPageComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly isSubmitting = signal(false);
  readonly errorMessage = signal('');

  readonly form = this.fb.nonNullable.group({
    tenantCode: ['DEMO', Validators.required],
    userName: ['admin', Validators.required],
    password: ['P@ssw0rd!', Validators.required],
  });

  submit(): void {
    if (this.form.invalid || this.isSubmitting()) {
      return;
    }

    this.errorMessage.set('');
    this.isSubmitting.set(true);

    const { tenantCode, userName, password } = this.form.getRawValue();
    this.authService.login(tenantCode, userName, password).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        void this.router.navigate(['/workspace']);
      },
      error: () => {
        this.isSubmitting.set(false);
        this.errorMessage.set('Authentication failed. Verify the tenant, user name, and password.');
      },
    });
  }
}
