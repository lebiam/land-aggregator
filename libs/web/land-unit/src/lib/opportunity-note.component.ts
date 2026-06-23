import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import type { LandUnitDetailDto, OpportunityNoteDto } from '@ws/api-client';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'la-opportunity-note',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [DecimalPipe, ButtonModule],
  template: `
    @if (note(); as n) {
      <article class="la-note" data-testid="opportunity-note">
        <header class="la-note__header">
          <h2>{{ n.title }}</h2>
          <p-button
            label="Imprimer / Enregistrer en PDF"
            icon="pi pi-print"
            size="small"
            severity="secondary"
            (onClick)="print()"
            data-testid="print-note"
          ></p-button>
        </header>

        <p class="la-note__summary">{{ n.summary }}</p>

        @if (landUnit(); as lu) {
          <section>
            <h3>Localisation et assiette</h3>
            <ul>
              <li>Référence : {{ lu.id }}</li>
              <li>Surface totale : {{ lu.totalAreaSquareMeters | number: '1.0-0' }} m²</li>
              <li>Parcelles : {{ lu.parcels.length }}</li>
            </ul>
          </section>
        }

        <section>
          <h3>Recommandation</h3>
          <p class="la-note__reco" data-testid="note-recommendation">{{ n.recommendation }}</p>
        </section>

        <section>
          <h3>Points forts</h3>
          <ul>@for (s of n.strengths; track s) { <li>{{ s }}</li> }</ul>
        </section>

        <section>
          <h3>Points de vigilance</h3>
          <ul>@for (w of n.weaknesses; track w) { <li>{{ w }}</li> }</ul>
        </section>

        <section>
          <h3>Risques et données manquantes</h3>
          <ul>@for (r of n.risks; track r) { <li>{{ r }}</li> }</ul>
        </section>

        <section>
          <h3>Hypothèses</h3>
          <ul>@for (a of n.assumptions; track a) { <li>{{ a }}</li> }</ul>
        </section>

        @if (n.provenance; as p) {
          <section>
            <h3>Provenance des données</h3>
            <p>{{ p.sourceName }} — version {{ p.sourceVersion }}</p>
          </section>
        }

        <footer class="la-note__disclaimer">{{ n.disclaimer }}</footer>
      </article>
    }
  `,
  styles: [
    `
      .la-note { background: #fff; padding: 1rem 1.25rem; border: 1px solid #e0e0e0; border-radius: 8px; }
      .la-note__header { display: flex; justify-content: space-between; align-items: center; gap: 1rem; }
      .la-note h2 { margin: 0; font-size: 1.2rem; }
      .la-note h3 { font-size: 0.95rem; margin: 0.9rem 0 0.3rem; color: #37474f; }
      .la-note__summary { font-size: 0.9rem; line-height: 1.45; }
      .la-note__reco { font-weight: 700; color: #1b5e20; }
      .la-note ul { margin: 0; padding-left: 1.1rem; font-size: 0.85rem; }
      .la-note__disclaimer { margin-top: 1rem; font-size: 0.72rem; color: #8d6e63; font-style: italic; }

      @media print {
        :host { display: block; }
      }
    `,
  ],
})
export class OpportunityNoteComponent {
  readonly note = input<OpportunityNoteDto | null>(null);
  readonly landUnit = input<LandUnitDetailDto | null>(null);

  protected print(): void {
    if (typeof window !== 'undefined') {
      window.print();
    }
  }
}
