import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { MoneyPipe, StatusLabelPipe } from '../shared/order-format.pipes';
import { ProductRow } from './product.service';

@Component({
  selector: 'tr[appProductRow]',
  standalone: true,
  imports: [CommonModule, MoneyPipe, StatusLabelPipe],
  templateUrl: './product-row.component.html',
})
export class ProductRowComponent {
  @Input({ required: true }) product!: ProductRow;

  isLowStock(product: ProductRow): boolean {
    return product.stock < 5;
  }
}