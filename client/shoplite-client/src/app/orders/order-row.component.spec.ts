/// <reference types="jasmine" />

import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Observable, of, throwError } from 'rxjs';
import { OrderListComponent } from './order-list.component';
import { OrderRow, OrderService } from './order.service';

describe('OrderListComponent messages', () => {
  function messageFor(source: Observable<OrderRow[]>) {
    TestBed.configureTestingModule({
      providers: [
        { provide: OrderService, useValue: { getOrders: () => source } },
      ],
    });
    const page = TestBed.createComponent(OrderListComponent);
    page.detectChanges();
    return page.componentInstance.error;
  }
  const fail = (status: number) =>
    throwError(() => new HttpErrorResponse({ status }));

  it('explains status 0', () => {
    expect(messageFor(fail(0))).toBe(
      'Could not load orders. Server not reachable.');
  });
  it('shows the status of an HTTP error', () => {
    expect(messageFor(fail(404))).toBe(
      'Could not load orders. Status 404.');
  });
  it('shows a message for an empty list', () => {
    expect(messageFor(of([]))).toBe('No orders yet.');
  });
});
