import { Route } from '@angular/router';
import { HomeComponent } from './home.component';

export const homeRoutes: Route = {
  path: '',
  title: 'Home',
  data: { icon: 'home', localizedTitle: 'HelpdeskGeneral__Home:Header' },
  component: HomeComponent,
};
