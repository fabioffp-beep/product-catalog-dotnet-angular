import { Component, OnInit, inject, computed, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ProductsService } from '../../../core/products';
import { Product } from '../../../models/product';
import { RouterLink } from '@angular/router';


@Component({
  imports: [CurrencyPipe, RouterLink],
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

  goTo(page: number) {
    this.page.set(page);
    this.load();
  }
}
