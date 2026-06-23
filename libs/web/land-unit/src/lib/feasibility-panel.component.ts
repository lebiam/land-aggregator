import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import type { FeasibilityScenarioDto } from '@ws/api-client';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';

@Component({
  selector: 'la-feasibility-panel',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [DecimalPipe, CardModule, TagModule],
  template: `
    @if (scenario(); as f) {
      <p-card header="Scénario de faisabilité (indicatif)" data-testid="feasibility-panel">
        <dl class="la-grid">
          <dt>Surface plancher estimée</dt>
          <dd>{{ f.estimatedBuildableFloorAreaSquareMeters | number: '1.0-0' }} m²</dd>
          <dt>Logements estimés</dt><dd>{{ f.estimatedHousingCount }}</dd>
          <dt>Stationnements estimés</dt><dd>{{ f.estimatedParkingCount }}</dd>
          <dt>Niveau de risque</dt>
          <dd><p-tag [value]="riskLabel(f.riskLevel)" [severity]="riskSeverity(f.riskLevel)"></p-tag></dd>
        </dl>
        <p class="la-disclaimer">{{ disclaimer() }}</p>
        <p class="la-version">Version de calcul : {{ f.calculationVersion }}</p>
      </p-card>
    }
  `,
  styles: [
    `
      .la-grid { display: grid; grid-template-columns: auto 1fr; gap: 0.3rem 0.75rem; font-size: 0.85rem; margin: 0 0 0.6rem; }
      .la-grid dt { font-weight: 600; color: #455a64; }
      .la-grid dd { margin: 0; }
      .la-disclaimer { font-size: 0.75rem; color: #8d6e63; font-style: italic; }
      .la-version { font-size: 0.72rem; color: #90a4ae; margin: 0.4rem 0 0; }
    `,
  ],
})
export class FeasibilityPanelComponent {
  readonly scenario = input<FeasibilityScenarioDto | null>(null);

  protected readonly disclaimer = computed(() => {
    const f = this.scenario();
    if (!f) {
      return '';
    }
    try {
      const assumptions = JSON.parse(f.assumptionsJson) as { disclaimer?: string };
      return assumptions.disclaimer ?? f.warnings[0] ?? '';
    } catch {
      return f.warnings[0] ?? '';
    }
  });

  protected riskLabel(level: string): string {
    switch (level) {
      case 'Low':
        return 'Faible';
      case 'Medium':
        return 'Modéré';
      case 'High':
        return 'Élevé';
      default:
        return level;
    }
  }

  protected riskSeverity(level: string): 'success' | 'warn' | 'danger' | 'info' {
    switch (level) {
      case 'Low':
        return 'success';
      case 'Medium':
        return 'warn';
      case 'High':
        return 'danger';
      default:
        return 'info';
    }
  }
}
