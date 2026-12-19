import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiUrlService } from '../shared/api-url.service';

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
    private readonly url = inject(ApiUrlService).to('orders');

  getOrders(): Observable<OrderRow[]> {
    return this.http.get<OrderRow[]>(this.url);
  }
}
