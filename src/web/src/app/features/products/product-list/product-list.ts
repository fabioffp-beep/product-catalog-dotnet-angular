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

  constructor() {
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
    this.productService.getList(this.page(), this.pageSize).subscribe({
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

  goTo(page: number) {
    this.page.set(page);
    this.load();
  }
}
