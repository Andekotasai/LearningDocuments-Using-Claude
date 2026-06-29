import { HttpInterceptorFn } from '@angular/common/http';

export const httpInterceptorInterceptor: HttpInterceptorFn = (req, next) => {
  var dt=req.clone({
    withCredentials:true
  })
  return next(dt);
};
