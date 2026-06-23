import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterOutlet],
  template: `
    <header class="la-header">
      <h1>Agrégateur foncier</h1>
      <span class="la-header__tag">Land Aggregator — V0 (données fictives)</span>
    </header>
    <main class="la-main">
      <router-outlet></router-outlet>
    </main>
  `,
  styles: [
    `
      :host { display: block; min-height: 100vh; background: #eceff1; }
      .la-header {
        display: flex; align-items: baseline; gap: 1rem;
        padding: 0.75rem 1.25rem; background: #1b5e20; color: #fff;
      }
      .la-header h1 { margin: 0; font-size: 1.25rem; }
      .la-header__tag { font-size: 0.78rem; opacity: 0.85; }
      .la-main { padding: 1rem 1.25rem; }
    `,
  ],
})
export class App {
  protected readonly title = 'land-aggregator-web';
}
