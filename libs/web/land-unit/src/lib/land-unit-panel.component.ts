import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import type { LandUnitDetailDto } from '@ws/api-client';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';
import { FeasibilityPanelComponent } from './feasibility-panel.component';
import { OpportunityNoteComponent } from './opportunity-note.component';
import { ScorePanelComponent } from './score-panel.component';

@Component({
  selector: 'la-land-unit-panel',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    ButtonModule,
    CardModule,
    TagModule,
    ScorePanelComponent,
    FeasibilityPanelComponent,
    OpportunityNoteComponent,
  ],
  template: `
    @if (landUnit(); as lu) {
      <div class="la-stack" data-testid="land-unit-panel">
        <p-card [header]="lu.name">
          <dl class="la-grid">
            <dt>Statut</dt><dd><p-tag [value]="lu.status"></p-tag></dd>
            <dt>Surface totale</dt><dd>{{ lu.totalAreaSquareMeters | number: '1.0-0' }} m²</dd>
            <dt>Parcelles</dt><dd>{{ lu.parcelCount }}</dd>
            <dt>Créée par</dt><dd>{{ lu.createdBy }}</dd>
          </dl>

          <div class="la-actions">
            <p-button label="Calculer le score" icon="pi pi-chart-bar"
              [loading]="scoringBusy()" (onClick)="computeScore.emit()" data-testid="compute-score"></p-button>
            <p-button label="Générer la faisabilité" icon="pi pi-building" severity="help"
              [loading]="feasibilityBusy()" (onClick)="computeFeasibility.emit()" data-testid="compute-feasibility"></p-button>
            <p-button label="Générer la note" icon="pi pi-file-edit" severity="success"
              [loading]="noteBusy()" (onClick)="generateNote.emit()" data-testid="generate-note"></p-button>
          </div>
        </p-card>

        <la-score-panel [score]="lu.latestScore"></la-score-panel>
        <la-feasibility-panel [scenario]="lu.latestFeasibility"></la-feasibility-panel>
        <la-opportunity-note [note]="lu.latestNote" [landUnit]="lu"></la-opportunity-note>
      </div>
    } @else {
      <p class="la-empty">Créez une assiette foncière pour lancer l'analyse.</p>
    }
  `,
  styles: [
    `
      .la-stack { display: flex; flex-direction: column; gap: 0.85rem; }
      .la-grid { display: grid; grid-template-columns: auto 1fr; gap: 0.3rem 0.75rem; font-size: 0.85rem; margin: 0 0 0.6rem; }
      .la-grid dt { font-weight: 600; color: #455a64; }
      .la-grid dd { margin: 0; }
      .la-actions { display: flex; flex-wrap: wrap; gap: 0.5rem; }
      .la-empty { color: #78909c; font-size: 0.85rem; }
    `,
  ],
})
export class LandUnitPanelComponent {
  readonly landUnit = input<LandUnitDetailDto | null>(null);
  readonly scoringBusy = input<boolean>(false);
  readonly feasibilityBusy = input<boolean>(false);
  readonly noteBusy = input<boolean>(false);

  readonly computeScore = output<void>();
  readonly computeFeasibility = output<void>();
  readonly generateNote = output<void>();
}
