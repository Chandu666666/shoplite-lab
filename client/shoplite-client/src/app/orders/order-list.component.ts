import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { OrderRow, OrderService } from './order.service';
import { OrderRowComponent } from './order-row.component';

@Component({
    selector: 'app-order-list',
    standalone: true,
    imports: [CommonModule, OrderRowComponent],
    templateUrl: './order-list.component.html',
})
export class OrderListComponent implements OnInit {
    private readonly orderService = inject(OrderService);
    private cdr = inject(ChangeDetectorRef);

    orders: OrderRow[] = [];
    error = '';
ngOnInit(): void {
    this.orderService.getOrders().subscribe({
      next: (rows) => {
        this.orders = rows;
        if (rows.length === 0) {
          this.error = 'No orders yet.';
        }
      },
      error: (err: HttpErrorResponse) => {
        console.error('Orders request failed', err);
        const reason = err.status === 0
          ? 'Server not reachable.'
          : `Status ${err.status}.`;
        this.error = `Could not load orders. ${reason}`;
      },
    });
  }

}
