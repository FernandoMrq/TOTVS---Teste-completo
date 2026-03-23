import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { catchError, Observable, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Product, ProductUpsertPayload } from './models/product.model';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/products`;

  list(): Observable<Product[]> {
    return this.http.get<Product[]>(this.baseUrl).pipe(catchError(this.handleError));
  }

  getById(id: string): Observable<Product> {
    return this.http.get<Product>(`${this.baseUrl}/${id}`).pipe(catchError(this.handleError));
  }

  create(payload: ProductUpsertPayload): Observable<Product> {
    return this.http.post<Product>(this.baseUrl, payload).pipe(catchError(this.handleError));
  }

  update(id: string, payload: ProductUpsertPayload): Observable<Product> {
    return this.http.put<Product>(`${this.baseUrl}/${id}`, payload).pipe(catchError(this.handleError));
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`).pipe(catchError(this.handleError));
  }

  getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      switch (error.status) {
        case 0:
          return 'Unable to connect. Check network and API URL.';
        case 400:
          return 'Invalid request. Check your input.';
        case 404:
          return 'Not found.';
        case 422:
          return error.error?.message ?? 'Validation failed.';
        case 500:
          return 'Server error. Try again later.';
        default:
          return error.error?.message ?? error.message ?? 'An error occurred.';
      }
    }
    if (error instanceof Error) {
      return error.message;
    }
    return 'An unexpected error occurred.';
  }

  private handleError(error: unknown): Observable<never> {
    return throwError(() => error);
  }
}
