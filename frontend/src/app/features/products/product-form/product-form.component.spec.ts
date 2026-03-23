import { ActivatedRoute, convertToParamMap, provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, expect, it, vi, beforeEach } from 'vitest';
import { ProductFormComponent } from './product-form.component';
import { ProductService } from '../product.service';

function createRouteWithoutId(): ActivatedRoute {
  return {
    snapshot: { paramMap: convertToParamMap({}) },
  } as unknown as ActivatedRoute;
}

function createRouteWithId(id: string): ActivatedRoute {
  return {
    snapshot: { paramMap: convertToParamMap({ id }) },
  } as unknown as ActivatedRoute;
}

function setupTestBed() {
  const getById = vi.fn();
  const create = vi.fn();
  const update = vi.fn();
  const serviceStub: Pick<ProductService, 'getById' | 'create' | 'update' | 'getErrorMessage'> = {
    getById,
    create,
    update,
    getErrorMessage: (err: unknown) => (err instanceof Error ? err.message : 'Error'),
  };

  return { getById, create, update, serviceStub };
}

describe('ProductFormComponent', () => {
  describe('new product mode', () => {
    let fixture: ComponentFixture<ProductFormComponent>;
    let router: Router;
    let create: ReturnType<typeof vi.fn>;

    beforeEach(async () => {
      const { getById, create: createFn, update, serviceStub } = setupTestBed();
      create = createFn;
      getById.mockReturnValue(of({ id: '1', name: 'Old', price: 5, description: 'D' }));
      createFn.mockReturnValue(of({ id: '2', name: 'Widget', price: 9.99, description: 'Desc' }));
      update.mockReturnValue(of({ id: '1', name: 'Updated', price: 12, description: 'New' }));

      await TestBed.configureTestingModule({
        imports: [ProductFormComponent],
        providers: [
          { provide: ProductService, useValue: serviceStub },
          { provide: ActivatedRoute, useValue: createRouteWithoutId() },
          provideRouter([]),
        ],
      }).compileComponents();

      router = TestBed.inject(Router);
      vi.spyOn(router, 'navigate');
    });

    it('should require name', () => {
      fixture = TestBed.createComponent(ProductFormComponent);
      fixture.detectChanges();
      const form = fixture.componentInstance.form;
      form.controls.name.setValue('');
      form.controls.price.setValue(1);
      form.controls.description.setValue('');
      expect(form.valid).toBe(false);
    });

    it('should be valid with defaults for new product', () => {
      fixture = TestBed.createComponent(ProductFormComponent);
      fixture.detectChanges();
      const form = fixture.componentInstance.form;
      form.controls.name.setValue('Widget');
      form.controls.price.setValue(9.99);
      form.controls.description.setValue('A widget');
      expect(form.valid).toBe(true);
    });

    it('should call create and navigate on submit', async () => {
      fixture = TestBed.createComponent(ProductFormComponent);
      fixture.detectChanges();
      const form = fixture.componentInstance.form;
      form.setValue({ name: 'Widget', price: 9.99, description: 'A widget' });

      fixture.componentInstance.submit();
      await fixture.whenStable();

      expect(create).toHaveBeenCalledWith({
        name: 'Widget',
        price: 9.99,
        description: 'A widget',
      });
      expect(router.navigate).toHaveBeenCalledWith(['/products']);
    });
  });

  describe('edit mode', () => {
    let fixture: ComponentFixture<ProductFormComponent>;
    let router: Router;
    let getById: ReturnType<typeof vi.fn>;
    let update: ReturnType<typeof vi.fn>;

    beforeEach(async () => {
      const { getById: g, create, update: u, serviceStub } = setupTestBed();
      getById = g;
      update = u;
      getById.mockReturnValue(of({ id: '1', name: 'Old', price: 5, description: 'D' }));
      create.mockReturnValue(of({ id: '2', name: 'Widget', price: 9.99, description: 'Desc' }));
      update.mockReturnValue(of({ id: '1', name: 'Updated', price: 12, description: 'New' }));

      await TestBed.configureTestingModule({
        imports: [ProductFormComponent],
        providers: [
          { provide: ProductService, useValue: serviceStub },
          provideRouter([{ path: 'products/:id/edit', component: ProductFormComponent }]),
          { provide: ActivatedRoute, useValue: createRouteWithId('1') },
        ],
      }).compileComponents();

      router = TestBed.inject(Router);
      vi.spyOn(router, 'navigate');
    });

    it('should call update and navigate on submit', async () => {
      fixture = TestBed.createComponent(ProductFormComponent);
      fixture.detectChanges();
      await fixture.whenStable();

      const form = fixture.componentInstance.form;
      form.setValue({ name: 'Updated', price: 12, description: 'New' });

      fixture.componentInstance.submit();
      await fixture.whenStable();

      expect(getById).toHaveBeenCalledWith('1');
      expect(update).toHaveBeenCalledWith('1', {
        name: 'Updated',
        price: 12,
        description: 'New',
      });
      expect(router.navigate).toHaveBeenCalledWith(['/products']);
    });

    it('should load product and patch form', async () => {
      fixture = TestBed.createComponent(ProductFormComponent);
      fixture.detectChanges();
      await fixture.whenStable();

      const form = fixture.componentInstance.form;
      expect(form.controls.name.value).toBe('Old');
      expect(form.controls.price.value).toBe(5);
      expect(form.controls.description.value).toBe('D');
    });

    it('should set loadError when getById fails', async () => {
      getById.mockReturnValue(throwError(() => new Error('Not found')));

      fixture = TestBed.createComponent(ProductFormComponent);
      fixture.detectChanges();
      await fixture.whenStable();

      expect(fixture.componentInstance.loadError()).toBeTruthy();
    });
  });
});
