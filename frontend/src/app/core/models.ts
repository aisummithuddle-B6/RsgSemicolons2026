export interface CurrentUser {
  tenantId: string;
  tenantCode: string;
  tenantName: string;
  tenantSchemaName: string;
  userId: string;
  userName: string;
  displayName: string;
  email: string;
  personaType: string;
  roles: string[];
  permissions: string[];
}

export interface LoginResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: CurrentUser;
}

export interface AdminDashboard {
  tenantId: string;
  tenantCode: string;
  tenantName: string;
  tenantSchemaName: string;
  userCount: number;
  roleCount: number;
  permissionCount: number;
  registeredSchemaCount: number;
}

export interface PermissionItem {
  permissionId: string;
  permissionCode: string;
  permissionName: string;
  moduleName: string;
  description: string;
}

export interface RoleItem {
  roleId: string;
  roleCode: string;
  roleName: string;
  isSystemRole: boolean;
  status: string;
  userCount: number;
  permissionCount: number;
  permissionCodes: string[];
}

export interface UserItem {
  userId: string;
  userName: string;
  displayName: string;
  email: string;
  personaType: string;
  status: string;
  roleCodes: string[];
  roleNames: string[];
}
