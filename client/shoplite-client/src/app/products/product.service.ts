import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiUrlService } from '../shared/api-url.service';

export interface ProductRow {
  id: number;
  name: string;
  category: string;
  price: number;
  stock: number;
}

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly url = inject(ApiUrlService).to('products');

  getProducts(): Observable<ProductRow[]> {
    return this.http.get<ProductRow[]>(this.url);
  }
}
