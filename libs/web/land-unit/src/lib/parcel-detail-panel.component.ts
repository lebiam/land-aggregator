import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import type { ParcelDetailDto } from '@ws/api-client';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';

@Component({
  selector: 'la-parcel-detail-panel',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [DecimalPipe, ButtonModule, CardModule, TagModule],
  template: `
    <p-card header="Détails de la parcelle">
      @if (parcel(); as p) {
        <dl class="la-grid">
          <dt>Référence cadastrale</dt><dd>{{ p.cadastralReference }}</dd>
          <dt>Commune</dt><dd>{{ p.cityName }} ({{ p.cityCode }})</dd>
          <dt>Surface</dt><dd>{{ p.areaSquareMeters | number: '1.0-0' }} m²</dd>
          <dt>Zonage</dt><dd><p-tag [value]="p.zoneCode"></p-tag></dd>
          <dt>Emprise bâtie</dt>
          <dd>{{ p.currentBuildingFootprintSquareMeters ? (p.currentBuildingFootprintSquareMeters | number: '1.0-0') + ' m²' : '—' }}</dd>
          <dt>Voisins</dt><dd>{{ p.neighbors.length }} parcelle(s) adjacente(s)</dd>
        </dl>
        <p-button
          [label]="selected() ? 'Retirer de la sélection' : 'Ajouter à la sélection'"
          [severity]="selected() ? 'secondary' : 'primary'"
          size="small"
          (onClick)="toggleSelect.emit(toSelected())"
          data-testid="toggle-select"
        ></p-button>
      } @else {
        <p class="la-empty">Cliquez sur une parcelle de la carte pour afficher ses détails.</p>
      }
    </p-card>
  `,
  styles: [
    `
      .la-grid {
        display: grid;
        grid-template-columns: auto 1fr;
        gap: 0.3rem 0.75rem;
        margin: 0 0 0.75rem;
        font-size: 0.85rem;
      }
      .la-grid dt { font-weight: 600; color: #455a64; }
      .la-grid dd { margin: 0; }
      .la-empty { color: #78909c; font-size: 0.85rem; }
    `,
  ],
})
export class ParcelDetailPanelComponent {
  readonly parcel = input<ParcelDetailDto | null>(null);
  readonly selected = input<boolean>(false);
  readonly toggleSelect = output<{ id: string; cadastralReference: string; zoneCode: string; areaSquareMeters: number }>();

  protected readonly toSelected = computed(() => {
    const p = this.parcel();
    return p
      ? { id: p.id, cadastralReference: p.cadastralReference, zoneCode: p.zoneCode, areaSquareMeters: p.areaSquareMeters }
      : { id: '', cadastralReference: '', zoneCode: '', areaSquareMeters: 0 };
  });
}
