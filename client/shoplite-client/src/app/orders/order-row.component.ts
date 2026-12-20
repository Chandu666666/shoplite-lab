import { CommonModule } from '@angular/common';
import { Component, HostBinding, Input } from '@angular/core';
import { MoneyPipe, StatusLabelPipe } from '../shared/order-format.pipes';
import { isLargeOrder } from '../shared/order-rules';
import { OrderRow } from './order.service';

@Component({
    selector: 'tr[appOrderRow]',
    standalone: true,
    imports: [CommonModule, StatusLabelPipe, MoneyPipe],
    templateUrl: './order-row.component.html',
})
export class OrderRowComponent {
    @Input({ required: true }) order!: OrderRow;

    @HostBinding('class.large') 
    isLarge(order: OrderRow): boolean {
        return isLargeOrder(order.total);
    }
}
