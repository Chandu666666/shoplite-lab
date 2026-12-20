/// <reference types="jasmine" />

import { TestBed } from '@angular/core/testing';
import { OrderRowComponent } from './order-row.component';

describe('OrderRowComponent', () => {
  function render(status: number, total: number) {
    const row = TestBed.createComponent(OrderRowComponent);

    const order = {
      id: 7,
      customerName: 'Ava',
      status,
      total,
      lineCount: 2,
    };

    row.componentRef.setInput('order', order);
    row.detectChanges();

    return row.nativeElement as HTMLElement;
  }

  it('keeps the status word and money format', () => {
    const text = render(3, 1234.5).textContent;

    expect(text).toContain('Closed');
    expect(text).toContain('$1234.50');
  });

it('marks only totals above 500', () => {
  expect(render(1, 501).textContent).toContain('(Large)');
  expect(render(1, 500).textContent).not.toContain('(Large)');
});
});
