import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import type { ScoreDto } from '@ws/api-client';
import { CardModule } from 'primeng/card';

interface ScoreRow {
  label: string;
  value: number;
}

@Component({
  selector: 'la-score-panel',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [DecimalPipe, CardModule],
  template: `
    @if (score(); as s) {
      <p-card header="Score d'opportunité" data-testid="score-panel">
        <div class="la-global">
          <span class="la-global__value">{{ s.globalScore | number: '1.0-1' }}</span>
          <span class="la-global__max">/ 100</span>
        </div>

        <ul class="la-components">
          @for (row of rows(s); track row.label) {
            <li>
              <span>{{ row.label }}</span>
              <span class="la-bar"><span class="la-bar__fill" [style.width.%]="row.value"></span></span>
              <strong>{{ row.value | number: '1.0-0' }}</strong>
            </li>
          }
        </ul>

        <p class="la-explanation">{{ s.explanation }}</p>

        <ul class="la-warnings">
          @for (w of s.warnings; track w) {
            <li>{{ w }}</li>
          }
        </ul>
        <p class="la-version">Version de calcul : {{ s.calculationVersion }}</p>
      </p-card>
    }
  `,
  styles: [
    `
      .la-global { display: flex; align-items: baseline; gap: 0.35rem; margin-bottom: 0.75rem; }
      .la-global__value { font-size: 2.1rem; font-weight: 700; color: #1b5e20; }
      .la-global__max { color: #78909c; }
      .la-components { list-style: none; margin: 0 0 0.75rem; padding: 0; font-size: 0.82rem; }
      .la-components li { display: grid; grid-template-columns: 13rem 1fr 2rem; align-items: center; gap: 0.5rem; padding: 2px 0; }
      .la-bar { background: #eceff1; border-radius: 4px; height: 8px; overflow: hidden; }
      .la-bar__fill { display: block; height: 100%; background: #66bb6a; }
      .la-explanation { font-size: 0.85rem; line-height: 1.4; }
      .la-warnings { font-size: 0.75rem; color: #8d6e63; padding-left: 1.1rem; margin: 0.5rem 0 0; }
      .la-version { font-size: 0.72rem; color: #90a4ae; margin: 0.4rem 0 0; }
    `,
  ],
})
export class ScorePanelComponent {
  readonly score = input<ScoreDto | null>(null);

  protected rows(s: ScoreDto): ScoreRow[] {
    return [
      { label: 'Urbanisme', value: s.urbanPlanningScore },
      { label: 'Géométrie', value: s.geometryScore },
      { label: 'Complexité parcellaire', value: s.parcelAssemblyScore },
      { label: 'Potentiel économique indicatif', value: s.financialPotentialScore },
      { label: 'Localisation', value: s.locationScore },
      { label: 'Risque', value: s.riskScore },
    ];
  }
}
