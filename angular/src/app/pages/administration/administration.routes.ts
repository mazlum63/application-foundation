import { Route, Routes } from '@angular/router';
import { RolesComponent } from './components/roles/roles.component';
import { UsersComponent } from './components/users/users.component';
import { authGuard } from '@shared/services/guards/auth/auth.guard';

export const routes: Routes = [
  {
    path: '',
    children: [
      {
        path: 'roles',
        title: 'Roles',
        component: RolesComponent,
        data: {
          localizedTitle: 'IdentityAccount__Administration:General:Roles',
          requiredPolicy: 'RoleRead',
        },
      },
      {
        path: 'users',
        title: 'Users',
        component: UsersComponent,
        data: {
          localizedTitle: 'IdentityAccount__Administration:General:Users',
          requiredPolicy: 'UserRead',
        },
      },
    ],
  },
];

export const administrationRoutes: Route = {
  path: 'administration',
  title: 'Administration',
  loadChildren: () => routes,
  data: { icon: 'manage_accounts', localizedTitle: 'IdentityAccount__Administration:SideMenu' },
  canActivate: [authGuard],
};
