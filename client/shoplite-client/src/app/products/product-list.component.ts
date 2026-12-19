import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';

interface ProductRow {
  id: number;
  name: string;
  category: string;
  price: number;
  stock: number;
}

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './product-list.component.html',
})
export class ProductListComponent implements OnInit {
  private http = inject(HttpClient);
  private cdr = inject(ChangeDetectorRef);

  products: ProductRow[] = [];
  error = '';

  ngOnInit(): void {
    this.http.get<ProductRow[]>('https://localhost:5001/api/products')
      .subscribe({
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

  statusLabel(status: number): string {
    if (status === 1) return 'Open';
    if (status === 2) return 'Paid';
    if (status === 3) return 'Closed';
    return 'Unknown';
  }

  formatTotal(value: number): string {
    return '$' + (Math.round(value * 100) / 100).toFixed(2);
  }

  isLowStock(product: ProductRow): boolean {
    return product.stock < 5;
  }
}
