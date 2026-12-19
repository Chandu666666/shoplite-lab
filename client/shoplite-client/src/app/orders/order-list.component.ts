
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
                this.cdr.markForCheck();
            },
            error: (err) => {
                console.error('Orders API error:', err);
                this.error = 'Could not load orders. Check that the API is running.';
                this.cdr.markForCheck();
            },
        });
    }
}
