
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';

interface OrderRow {
    id: number;
    customerName: string;
    status: number;
    total: number;
    lineCount: number;
}

@Component({
    selector: 'app-order-list',
    standalone: true,
    imports: [CommonModule],
    templateUrl: './order-list.component.html',
})
export class OrderListComponent implements OnInit {
    private http = inject(HttpClient);
    private cdr = inject(ChangeDetectorRef);

    orders: OrderRow[] = [];
    error = '';

    ngOnInit(): void {
        this.http.get<OrderRow[]>('https://localhost:5001/api/orders').subscribe({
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

    statusLabel(status: number): string {
        if (status === 1) return 'Open';
        if (status === 2) return 'Paid';
        if (status === 3) return 'Closed';
        return 'Unknown';
    }

    formatTotal(value: number): string {
        return '$' + (Math.round(value * 100) / 100).toFixed(2);
    }

    isLarge(order: OrderRow): boolean {
        return order.total > 500;
    }
}
