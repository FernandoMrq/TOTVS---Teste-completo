import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { Product } from '../models/product.model';
import { ProductService } from '../product.service';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterLink, ConfirmDialogComponent],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductListComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly destroyRef = inject(DestroyRef);

  readonly products = signal<Product[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly confirmVisible = signal(false);
  readonly confirmTitle = signal('Delete product');
  readonly confirmMessage = signal('');
  private pendingDeleteId: string | null = null;

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading.set(true);
    this.error.set(null);
    this.productService
      .list()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false)),
      )
      .subscribe({
        next: (items) => this.products.set(items),
        error: (err) => this.error.set(this.productService.getErrorMessage(err)),
      });
  }

  requestDelete(id: string, name: string): void {
    this.pendingDeleteId = id;
    this.confirmTitle.set('Delete product');
    this.confirmMessage.set(`Delete "${name}"?`);
    this.confirmVisible.set(true);
  }

  onConfirmDelete(): void {
    const id = this.pendingDeleteId;
    this.confirmVisible.set(false);
    this.pendingDeleteId = null;
    if (!id) return;

    this.productService
      .delete(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.loadProducts(),
        error: (err) => this.error.set(this.productService.getErrorMessage(err)),
      });
  }

  onCancelDelete(): void {
    this.confirmVisible.set(false);
    this.pendingDeleteId = null;
  }
}
