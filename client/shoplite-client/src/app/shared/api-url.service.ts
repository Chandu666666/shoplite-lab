import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ApiUrlService {
  private readonly base = 'https://localhost:5001/api';

  to(resource: string): string {
    return `${this.base}/${resource}`;
  }
}
