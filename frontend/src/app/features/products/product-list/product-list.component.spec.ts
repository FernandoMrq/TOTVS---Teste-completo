import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, expect, it, vi, beforeEach } from 'vitest';
import { ProductListComponent } from './product-list.component';
import { ProductService } from '../product.service';

describe('ProductListComponent', () => {
  let fixture: ComponentFixture<ProductListComponent>;
  const list = vi.fn();
  const deleteFn = vi.fn();

  beforeEach(async () => {
    vi.clearAllMocks();
    list.mockReturnValue(of([{ id: '1', name: 'Item', price: 10, description: 'Test' }]));
    deleteFn.mockReturnValue(of(void 0));

    const serviceStub: Pick<ProductService, 'list' | 'delete' | 'getErrorMessage'> = {
      list,
      delete: deleteFn,
      getErrorMessage: (err: unknown) => (err instanceof Error ? err.message : 'Error'),
    };

    await TestBed.configureTestingModule({
      imports: [ProductListComponent],
      providers: [{ provide: ProductService, useValue: serviceStub }, provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductListComponent);
  });

  it('should load products on init', async () => {
    fixture.detectChanges();
    await fixture.whenStable();
    expect(list).toHaveBeenCalled();
    expect(fixture.componentInstance.products().length).toBe(1);
    expect(fixture.componentInstance.loading()).toBe(false);
  });

  it('should set error when list fails', async () => {
    list.mockReturnValue(throwError(() => new Error('network')));
    fixture.detectChanges();
    await fixture.whenStable();
    expect(fixture.componentInstance.error()).toBeTruthy();
  });

  it('should call delete and reload when user confirms', async () => {
    fixture.detectChanges();
    await fixture.whenStable();

    fixture.componentInstance.requestDelete('1', 'Item');
    fixture.componentInstance.onConfirmDelete();
    await fixture.whenStable();

    expect(deleteFn).toHaveBeenCalledWith('1');
    expect(list).toHaveBeenCalledTimes(2);
  });

  it('should not call delete when user cancels confirmation', async () => {
    fixture.detectChanges();
    await fixture.whenStable();

    const listCallCountBefore = list.mock.calls.length;
    fixture.componentInstance.requestDelete('1', 'Item');
    fixture.componentInstance.onCancelDelete();

    expect(deleteFn).not.toHaveBeenCalled();
    expect(list.mock.calls.length).toBe(listCallCountBefore);
  });

  it('should set error when delete fails', async () => {
    deleteFn.mockReturnValue(throwError(() => new Error('Delete failed')));

    fixture.detectChanges();
    await fixture.whenStable();

    fixture.componentInstance.requestDelete('1', 'Item');
    fixture.componentInstance.onConfirmDelete();
    await fixture.whenStable();

    expect(fixture.componentInstance.error()).toBeTruthy();
  });
});
