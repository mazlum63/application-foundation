import { Route } from '@angular/router';
import { NotFoundComponent } from './not-found.component';

export const notFoundRoute: Route = {
  path: '**',
  title: 'Not-Found',
  component: NotFoundComponent,
  data: { icon: 'warning', localizedTitle: 'Not Found' },
};
