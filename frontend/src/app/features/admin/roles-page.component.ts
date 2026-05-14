import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AdminService } from '../../core/admin.service';
import { PermissionItem, RoleItem } from '../../core/models';

@Component({
  selector: 'app-roles-page',
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="page">
      <header class="header">
        <div>
          <p class="eyebrow">Admin</p>
          <h2>Role management</h2>
        </div>
      </header>

      <section class="layout">
        <div class="panel list-panel">
          <div class="panel-header">
            <h3>Tenant roles</h3>
            <button type="button" (click)="startCreate()">New role</button>
          </div>

          <table *ngIf="roles() as items">
            <thead>
              <tr>
                <th>Role</th>
                <th>Permissions</th>
                <th>Users</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let role of items" (click)="edit(role)" [class.selected]="selectedRoleId() === role.roleId">
                <td>
                  <strong>{{ role.roleName }}</strong>
                  <div>{{ role.roleCode }}</div>
                </td>
                <td>{{ role.permissionCount }}</td>
                <td>{{ role.userCount }}</td>
              </tr>
            </tbody>
          </table>
        </div>

        <form class="panel form-panel" [formGroup]="form" (ngSubmit)="save()">
          <div class="panel-header">
            <h3>{{ selectedRoleId() ? 'Edit role' : 'Create role' }}</h3>
          </div>

          <label><span>Role code</span><input formControlName="roleCode" /></label>
          <label><span>Role name</span><input formControlName="roleName" /></label>
          <label><span>Status</span><input formControlName="status" /></label>

          <div class="checkbox-group" *ngIf="permissions() as permissionItems">
            <span>Permissions</span>
            <label class="checkbox" *ngFor="let permission of permissionItems">
              <input
                type="checkbox"
                [checked]="selectedPermissionCodes().has(permission.permissionCode)"
                (change)="togglePermission(permission.permissionCode, $any($event.target).checked)" />
              <span>
                <strong>{{ permission.permissionCode }}</strong>
                <small>{{ permission.permissionName }}</small>
              </span>
            </label>
          </div>

          <p class="message">{{ message() }}</p>

          <div class="actions">
            <button type="submit" [disabled]="form.invalid">Save role</button>
          </div>
        </form>
      </section>
    </div>
  `,
  styleUrl: './roles-page.component.css',
})
export class RolesPageComponent {
  private readonly adminService = inject(AdminService);
  private readonly fb = inject(FormBuilder);

  readonly roles = toSignal(this.adminService.getRoles());
  readonly permissions = toSignal(this.adminService.getPermissions());
  readonly selectedRoleId = signal<string | null>(null);
  readonly selectedPermissionCodes = signal<Set<string>>(new Set<string>());
  readonly message = signal('');

  readonly form = this.fb.nonNullable.group({
    roleCode: ['', Validators.required],
    roleName: ['', Validators.required],
    status: ['Active', Validators.required],
  });

  startCreate(): void {
    this.selectedRoleId.set(null);
    this.selectedPermissionCodes.set(new Set<string>());
    this.form.reset({
      roleCode: '',
      roleName: '',
      status: 'Active',
    });
  }

  edit(role: RoleItem): void {
    this.selectedRoleId.set(role.roleId);
    this.selectedPermissionCodes.set(new Set(role.permissionCodes));
    this.form.reset({
      roleCode: role.roleCode,
      roleName: role.roleName,
      status: role.status,
    });
  }

  togglePermission(permissionCode: string, checked: boolean): void {
    const next = new Set(this.selectedPermissionCodes());
    if (checked) {
      next.add(permissionCode);
    } else {
      next.delete(permissionCode);
    }

    this.selectedPermissionCodes.set(next);
  }

  save(): void {
    if (this.form.invalid) {
      return;
    }

    const { roleCode, roleName, status } = this.form.getRawValue();
    this.adminService
      .saveRole({
        roleId: this.selectedRoleId(),
        roleCode,
        roleName,
        status,
        permissionCodes: Array.from(this.selectedPermissionCodes()),
      })
      .subscribe(() => {
        this.message.set('Role saved successfully.');
        window.location.reload();
      });
  }
}
