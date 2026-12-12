import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterLink, RouterOutlet],
  template: `
    <header>
      <h1>ShopLite</h1>
      <nav><a routerLink="/orders">Orders</a><a routerLink="/products">Products</a></nav>
    </header>
    <main><router-outlet /></main>
  `,
})
export class AppComponent {}
