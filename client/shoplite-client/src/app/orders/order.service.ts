import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface OrderRow {
  id: number;
  customerName: string;
  status: number;
  total: number;
  lineCount: number;
}

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly url = 'https://localhost:5001/api/orders';

  getOrders(): Observable<OrderRow[]> {
    return this.http.get<OrderRow[]>(this.url);
  }
}
