import { Routes } from '@angular/router';
import { administrationRoutes } from './pages/administration/administration.routes';
import {
  confirmEmailRoute,
  profileRoutes,
} from './pages/profile/profile.routes';
import { homeRoutes } from './pages/home/home.routes';
import { notFoundRoute } from '@shared/components/not-found/not-found.route';
//import { FeatureTesterComponent } from './pages/feature-tester/feature-tester.component';


// use this if you dont use accordion menu
export const sideMenuSingleRoutes: Routes = [

  //   {
  //   path: 'featureTester',
  //   title: 'Feature-Tester',
  //   component: FeatureTesterComponent,
  //   data: { icon: 'extension', localizedTitle: 'Feature Tester' },
  // }
];

export const routes: Routes = [
  homeRoutes,
  profileRoutes,
  confirmEmailRoute,
  administrationRoutes,
  ...sideMenuSingleRoutes,
  notFoundRoute,
];
