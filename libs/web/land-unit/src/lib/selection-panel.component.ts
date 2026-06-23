import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import type { SelectedParcel } from '@ws/map';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';

@Component({
  selector: 'la-selection-panel',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [DecimalPipe, FormsModule, ButtonModule, CardModule, InputTextModule],
  template: `
    <p-card [header]="'Parcelles sélectionnées (' + parcels().length + ')'">
      @if (parcels().length === 0) {
        <p class="la-empty">Sélectionnez une ou plusieurs parcelles contiguës sur la carte.</p>
      } @else {
        <ul class="la-list" data-testid="selection-list">
          @for (p of parcels(); track p.id) {
            <li>
              <span>{{ p.cadastralReference }} — {{ p.zoneCode }} — {{ p.areaSquareMeters | number: '1.0-0' }} m²</span>
              <button type="button" class="la-remove" (click)="remove.emit(p.id)" aria-label="Retirer">✕</button>
            </li>
          }
        </ul>

        <label class="la-field">
          <span>Nom de l'assiette</span>
          <input
            type="text"
            pInputText
            [ngModel]="name()"
            (ngModelChange)="name.set($event)"
            maxlength="160"
            placeholder="Ex. Assiette Quartier Démonstration"
            data-testid="land-unit-name"
          />
        </label>

        <div class="la-actions">
          <p-button
            label="Créer une assiette foncière"
            icon="pi pi-check"
            [loading]="creating()"
            [disabled]="!canCreate()"
            (onClick)="create.emit(name().trim())"
            data-testid="create-land-unit"
          ></p-button>
          <p-button label="Vider" severity="secondary" size="small" (onClick)="clear.emit()"></p-button>
        </div>
      }
    </p-card>
  `,
  styles: [
    `
      .la-empty { color: #78909c; font-size: 0.85rem; }
      .la-list { list-style: none; margin: 0 0 0.75rem; padding: 0; font-size: 0.85rem; }
      .la-list li { display: flex; justify-content: space-between; align-items: center; padding: 2px 0; }
      .la-remove { border: none; background: transparent; color: #b71c1c; cursor: pointer; font-size: 0.9rem; }
      .la-field { display: flex; flex-direction: column; gap: 0.25rem; margin-bottom: 0.75rem; font-size: 0.85rem; }
      .la-field input { padding: 0.4rem 0.5rem; border: 1px solid #cfd8dc; border-radius: 4px; }
      .la-actions { display: flex; gap: 0.5rem; align-items: center; }
    `,
  ],
})
export class SelectionPanelComponent {
  readonly parcels = input<SelectedParcel[]>([]);
  readonly creating = input<boolean>(false);

  readonly create = output<string>();
  readonly remove = output<string>();
  readonly clear = output<void>();

  protected readonly name = signal('');
  protected readonly canCreate = computed(() => this.parcels().length > 0 && this.name().trim().length > 0);
}
