export interface PermissionsChange {
  permissions: PermissionProperties[];
}

export interface PermissionProperties {
  name: string;
  isGranted: boolean;
}
