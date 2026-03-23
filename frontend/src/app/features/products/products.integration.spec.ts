import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { ProductListComponent } from './product-list/product-list.component';
import { ProductService } from './product.service';
import { environment } from '../../../environments/environment';

describe('Products integration (Jasmine-style)', () => {
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductListComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([{ path: 'products', component: ProductListComponent }]),
      ],
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should load and display products from API', async () => {
    const fixture = TestBed.createComponent(ProductListComponent);
    fixture.detectChanges();

    const req = httpMock.expectOne(`${environment.apiBaseUrl}/products`);
    expect(req.request.method).toBe('GET');
    req.flush([
      { id: 'a1', name: 'Product A', price: 10, description: 'Desc A' },
      { id: 'b2', name: 'Product B', price: 20, description: 'Desc B' },
    ]);

    await fixture.whenStable();
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Product A');
    expect(compiled.textContent).toContain('Product B');
    expect(fixture.componentInstance.products().length).toBe(2);
  });

  it('should show error when API fails', async () => {
    const fixture = TestBed.createComponent(ProductListComponent);
    fixture.detectChanges();

    const req = httpMock.expectOne(`${environment.apiBaseUrl}/products`);
    req.flush('Server error', { status: 500, statusText: 'Internal Server Error' });

    await fixture.whenStable();
    fixture.detectChanges();

    expect(fixture.componentInstance.error()).toBeTruthy();
  });
});
