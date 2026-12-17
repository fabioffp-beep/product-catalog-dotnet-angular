import { Component, OnInit, inject, computed, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ProductsService } from '../../../core/products';
import { Product } from '../../../models/product';
import { RouterLink } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, of, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  imports: [CurrencyPipe, RouterLink, ReactiveFormsModule],
  selector: 'app-product-list',
  styleUrl: './product-list.css',
  templateUrl: './product-list.html',
})
export class ProductList implements OnInit {
  private readonly productService = inject(ProductsService);

  products = signal<Product[]>([]);

  page = signal(1);
  pageSize = 10;
  totalCount = signal(0);
  loading = signal(false);
  totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize)));

  searchControl = new FormControl('', { nonNullable: true });
  searching = signal(false);

  minStock = new FormControl<number | null>(null);
  maxStock = new FormControl<number | null>(null);

  sortBy = signal<string | undefined>(undefined);
  descending = signal(false);

  constructor() {
    //product search
    this.searchControl.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap((term) =>
          term.trim() ? this.productService.searchByName(term.trim()) : of(null),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((results) => {
        if (results) {
          this.searching.set(true);
          this.products.set(results);
        } else {
          this.searching.set(false);
          this.page.set(1);
          this.load();
        }
      });
  }

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.loading.set(true);

    this.productService
      .getList(this.page(), this.pageSize, this.sortBy(), this.descending())
      .subscribe({
        next: (res) => {
          this.products.set(res.items);
          this.totalCount.set(res.totalCount);
          this.loading.set(false);
        },
        error: () => this.loading.set(false),
      });
  }

  increaseStock(product: Product) {
    this.productService
      .addToStock(product.id, 1)
      .subscribe((updated) => this.replaceProduct(updated));
  }

  decreaseStock(product: Product) {
    this.productService
      .decrementStock(product.id, 1)
      .subscribe((updated) => this.replaceProduct(updated));
  }

  private replaceProduct(updated: Product) {
    this.products.update((list) => list.map((p) => (p.id === updated.id ? updated : p)));
  }

  applyStockFilter() {
    const min = this.minStock.value ?? 0;
    const max = this.maxStock.value ?? 2147483647; // int.MaxValue

    this.searchControl.setValue('', { emitEvent: false }); // don't trigger the search stream
    this.productService.byStockLevel(min, max).subscribe((results) => {
      this.searching.set(true);
      this.products.set(results);
    });
  }
  clearStockFilter() {
    this.minStock.setValue(null);
    this.maxStock.setValue(null);
    this.searching.set(false);
    this.page.set(1);
    this.load();
  }

  deleteProduct(product: Product) {
    if (!confirm(`Delete "${product.name}"? This cannot be undone.`)) {
      return;
    }
    
    this.productService.delete(product.id).subscribe(() => {
      // search/filter results aren't paged, so removing the row locally is enough
      if (this.searching()) {
        this.products.update((list) => list.filter((p) => p.id !== product.id));
        return;
      }

      // deleted the only row on a later page: step back one page
      if (this.products().length === 1 && this.page() > 1) {
        this.page.set(this.page() - 1);
      }

      this.load();
    });
  }

  sort(column: string) {
    if (this.sortBy() === column) {
      this.descending.set(!this.descending()); // same column: flip direction
    } else {
      this.sortBy.set(column); // new column: start ascending
      this.descending.set(false);
    }
    this.page.set(1);
    this.load();
  }
  arrow(column: string) {
    if (this.sortBy() !== column) return '';
    return this.descending() ? '▼' : '▲';
  }

  goTo(page: number) {
    this.page.set(page);
    this.load();
  }
}
