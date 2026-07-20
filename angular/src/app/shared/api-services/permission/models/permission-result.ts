export interface PermissionsResult {
  permissionGroups: PermissionResultGroup[];
}

export interface PermissionResultGroup {
  displayName: string;
  name: string;
  permissions: PermissionResult[];
}

export interface PermissionResult {
  displayName: string;
  name: string;
  isGranted: boolean;
}
