import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { environment } from '../../../environments/environment';
import { ProductService } from './product.service';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), ProductService],
    });
    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should GET products', () => {
    const mock = [{ id: '1', name: 'A', price: 1, description: '' }];

    service.list().subscribe((res) => {
      expect(res.length).toBe(1);
      expect(res[0].name).toBe('A');
    });

    const req = httpMock.expectOne(`${environment.apiBaseUrl}/products`);
    expect(req.request.method).toBe('GET');
    req.flush(mock);
  });

  it('should POST product', () => {
    const payload = { name: 'B', price: 2, description: 'Desc' };
    const response = { id: '2', name: 'B', price: 2, description: 'Desc' };

    service.create(payload).subscribe((res) => {
      expect(res.id).toBe('2');
    });

    const req = httpMock.expectOne(`${environment.apiBaseUrl}/products`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(response);
  });
});
