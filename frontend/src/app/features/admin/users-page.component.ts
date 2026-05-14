import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AdminService } from '../../core/admin.service';
import { RoleItem, UserItem } from '../../core/models';

@Component({
  selector: 'app-users-page',
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="page">
      <header class="header">
        <div>
          <p class="eyebrow">Admin</p>
          <h2>User management</h2>
        </div>
      </header>

      <section class="layout">
        <div class="panel list-panel">
          <div class="panel-header">
            <h3>Tenant users</h3>
            <button type="button" (click)="startCreate()">New user</button>
          </div>

          <table *ngIf="users() as items">
            <thead>
              <tr>
                <th>User</th>
                <th>Persona</th>
                <th>Roles</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let user of items" (click)="edit(user)" [class.selected]="selectedUserId() === user.userId">
                <td>
                  <strong>{{ user.displayName }}</strong>
                  <div>{{ user.userName }}</div>
                </td>
                <td>{{ user.personaType }}</td>
                <td>{{ user.roleNames.join(', ') }}</td>
                <td>{{ user.status }}</td>
              </tr>
            </tbody>
          </table>
        </div>

        <form class="panel form-panel" [formGroup]="form" (ngSubmit)="save()">
          <div class="panel-header">
            <h3>{{ selectedUserId() ? 'Edit user' : 'Create user' }}</h3>
          </div>

          <label><span>User name</span><input formControlName="userName" /></label>
          <label><span>Display name</span><input formControlName="displayName" /></label>
          <label><span>Email</span><input formControlName="email" /></label>
          <label><span>Persona type</span><input formControlName="personaType" /></label>
          <label><span>Status</span><input formControlName="status" /></label>
          <label><span>Password</span><input type="password" formControlName="password" /></label>

          <div class="checkbox-group">
            <span>Roles</span>
            <label class="checkbox" *ngFor="let role of roles() ?? []">
              <input
                type="checkbox"
                [checked]="selectedRoleCodes().has(role.roleCode)"
                (change)="toggleRole(role.roleCode, $any($event.target).checked)" />
              {{ role.roleName }}
            </label>
          </div>

          <p class="message">{{ message() }}</p>

          <div class="actions">
            <button type="submit" [disabled]="form.invalid">Save user</button>
          </div>
        </form>
      </section>
    </div>
  `,
  styleUrl: './users-page.component.css',
})
export class UsersPageComponent {
  private readonly adminService = inject(AdminService);
  private readonly fb = inject(FormBuilder);

  readonly users = toSignal(this.adminService.getUsers());
  readonly roles = toSignal(this.adminService.getRoles());
  readonly selectedUserId = signal<string | null>(null);
  readonly message = signal('');
  readonly selectedRoleCodes = signal<Set<string>>(new Set<string>());

  readonly form = this.fb.nonNullable.group({
    userName: ['', Validators.required],
    displayName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    personaType: ['', Validators.required],
    status: ['Active', Validators.required],
    password: [''],
  });

  startCreate(): void {
    this.selectedUserId.set(null);
    this.selectedRoleCodes.set(new Set<string>());
    this.form.reset({
      userName: '',
      displayName: '',
      email: '',
      personaType: '',
      status: 'Active',
      password: '',
    });
  }

  edit(user: UserItem): void {
    this.selectedUserId.set(user.userId);
    this.selectedRoleCodes.set(new Set(user.roleCodes));
    this.form.reset({
      userName: user.userName,
      displayName: user.displayName,
      email: user.email,
      personaType: user.personaType,
      status: user.status,
      password: '',
    });
  }

  toggleRole(roleCode: string, checked: boolean): void {
    const next = new Set(this.selectedRoleCodes());
    if (checked) {
      next.add(roleCode);
    } else {
      next.delete(roleCode);
    }

    this.selectedRoleCodes.set(next);
  }

  save(): void {
    if (this.form.invalid) {
      return;
    }

    const { userName, displayName, email, personaType, status, password } = this.form.getRawValue();
    this.adminService
      .saveUser({
        userId: this.selectedUserId(),
        userName,
        displayName,
        email,
        personaType,
        status,
        password,
        roleCodes: Array.from(this.selectedRoleCodes()),
      })
      .subscribe(() => {
        this.message.set('User saved successfully.');
        window.location.reload();
      });
  }
}
