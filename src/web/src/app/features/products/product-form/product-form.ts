import { Component, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProductsService } from '../../../core/products';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Product, ProductRequest } from '../../../models/product';

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-product-form',
  styleUrl: './product-form.css',
  templateUrl: './product-form.html',
})
export class ProductForm implements OnInit {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly productsService = inject(ProductsService);
  private id = 0;
  product: Product | undefined; // update prod
  version = ''; // original version to send back

  form = this.fb.group({
    internalReference: ['', [Validators.required, Validators.maxLength(50)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    price: [0, [Validators.required, Validators.min(0.01)]],
    description: ['', Validators.maxLength(2000)],
    stock: [0, [Validators.required, Validators.min(0)]],
  });

  ngOnInit(): void {
    const paramId = this.route.snapshot.paramMap.get('id');

    if (paramId) {
      this.id = Number(paramId);

      this.productsService.getById(this.id).subscribe({
        next: (product) => {
          this.product = product;
          this.form.patchValue({
            internalReference: product.internalReference,
            name: product.name,
            price: product.price,
            description: product.description ?? '',
          });
        },
        error: () => this.router.navigate(['/']),
      });
    }
  }

  get isEdit() {
    return this.id > 0;
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const controls = this.form.controls;

    const commonFields: ProductRequest = {
      internalReference: controls.internalReference.value,
      name: controls.name.value,
      price: controls.price.value,
      description: controls.description.value,
    };

    //Update
    const request$ =
      this.product && this.id > 0
        ? this.productsService.update(this.id, { ...commonFields, version: this.product.version })
        : this.productsService.create({ ...commonFields, stock: controls.stock.value });

    request$.subscribe(() => this.router.navigate(['/']));
  }
}
