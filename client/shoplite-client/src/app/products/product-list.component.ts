import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ProductRow, ProductService } from './product.service';
import { ProductRowComponent } from './product-row.component';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, ProductRowComponent],
  templateUrl: './product-list.component.html',
})
export class ProductListComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly cdr = inject(ChangeDetectorRef);

  products: ProductRow[] = [];
  error = '';

  ngOnInit(): void {
    this.productService.getProducts().subscribe({
      next: (rows) => {
        this.products = rows;
        this.cdr.markForCheck();
      },
      error: (err) => {
        console.error('Products API error:', err);
        this.error = 'Could not load products. Check that the API is running.';
        this.cdr.markForCheck();
      },
    });
  }
}
