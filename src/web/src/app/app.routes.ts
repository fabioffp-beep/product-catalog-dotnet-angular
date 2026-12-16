import { Routes } from '@angular/router';
import { ProductList } from './features/products/product-list/product-list';
import { ProductForm } from './features/products/product-form/product-form';

export const routes: Routes = [
    {path:'', component: ProductList},
    {path:'products/new', component: ProductForm},
    {path:'products/:id/edit', component: ProductForm}
];
