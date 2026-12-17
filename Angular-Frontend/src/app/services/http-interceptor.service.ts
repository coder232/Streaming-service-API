import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SRV_URL } from '../app.config';

@Injectable({
  providedIn: 'root'
})
export class HTTPInterceptorService implements HttpInterceptor {
  intercept(req: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    let headers = req.headers;
    const token = localStorage.getItem('token');

    if (token) {
      headers = headers.append('Authorization', `Bearer ${token}`);
    }

    return next.handle(
      req.clone({
        headers,
        url: req.url.startsWith('http://') || req.url.startsWith('https://')
          ? req.url
          : `${SRV_URL}${req.url}`
      })
    );
  }
}
