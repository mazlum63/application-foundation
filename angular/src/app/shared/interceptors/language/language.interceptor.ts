import { HttpInterceptorFn } from '@angular/common/http';

export const languageInterceptor: HttpInterceptorFn = (req, next) => {
  const ticketSettings = JSON.parse(
    window.localStorage.getItem('ticketSettings')
  );
  req = req.clone({
    setHeaders: {
      'Accept-Language': ticketSettings.culture ? ticketSettings.culture : 'en',
    },
  });

  return next(req);
};
