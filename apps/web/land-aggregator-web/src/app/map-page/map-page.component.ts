import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  signal,
} from '@angular/core';
import {
  LandUnitApiService,
  ParcelApiService,
  type LandUnitDetailDto,
  type ParcelDetailDto,
  type ProblemDetails,
} from '@ws/api-client';
import { MapComponent, ParcelSelectionService, type SelectedParcel } from '@ws/map';
import {
  LandUnitPanelComponent,
  ParcelDetailPanelComponent,
  SelectionPanelComponent,
} from '@ws/land-unit';
import { DisclaimerBannerComponent } from '@ws/shared-ui';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-map-page',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    MapComponent,
    ParcelDetailPanelComponent,
    SelectionPanelComponent,
    LandUnitPanelComponent,
    DisclaimerBannerComponent,
  ],
  template: `
    <la-disclaimer-banner></la-disclaimer-banner>

    @if (errorMessage()) {
      <div class="la-error" role="alert" data-testid="error-banner">{{ errorMessage() }}</div>
    }

    <h2 class="la-title">Carte des opportunités</h2>

    <div class="la-layout">
      <section class="la-col la-col--map">
        <la-map (parcelClicked)="onParcelClicked($event)"></la-map>
      </section>

      <section class="la-col la-col--side">
        <la-parcel-detail-panel
          [parcel]="parcelDetail()"
          [selected]="detailSelected()"
          (toggleSelect)="onToggleSelect($event)"
        ></la-parcel-detail-panel>

        <la-selection-panel
          [parcels]="selection.selected()"
          [creating]="creating()"
          (create)="onCreate($event)"
          (remove)="onRemove($event)"
          (clear)="onClear()"
        ></la-selection-panel>
      </section>

      <section class="la-col la-col--analysis">
        <la-land-unit-panel
          [landUnit]="landUnit()"
          [scoringBusy]="scoring()"
          [feasibilityBusy]="feasibilityBusy()"
          [noteBusy]="noteBusy()"
          (computeScore)="onComputeScore()"
          (computeFeasibility)="onComputeFeasibility()"
          (generateNote)="onGenerateNote()"
        ></la-land-unit-panel>
      </section>
    </div>
  `,
  styles: [
    `
      .la-title { font-size: 1.05rem; margin: 0.75rem 0; }
      .la-error {
        margin: 0.5rem 0;
        padding: 0.6rem 0.85rem;
        background: #ffebee;
        border: 1px solid #ef9a9a;
        border-radius: 6px;
        color: #b71c1c;
        font-size: 0.85rem;
      }
      .la-layout {
        display: grid;
        grid-template-columns: minmax(0, 1.4fr) minmax(280px, 0.9fr) minmax(300px, 1fr);
        gap: 1rem;
        align-items: start;
      }
      .la-col--map { height: 72vh; min-height: 460px; }
      .la-col--side, .la-col--analysis { display: flex; flex-direction: column; gap: 0.85rem; }
      @media (max-width: 1100px) {
        .la-layout { grid-template-columns: 1fr; }
        .la-col--map { height: 55vh; }
      }
    `,
  ],
})
export class MapPageComponent {
  private readonly parcelApi = inject(ParcelApiService);
  private readonly landUnitApi = inject(LandUnitApiService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly selection = inject(ParcelSelectionService);

  protected readonly parcelDetail = signal<ParcelDetailDto | null>(null);
  protected readonly landUnit = signal<LandUnitDetailDto | null>(null);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly creating = signal(false);
  protected readonly scoring = signal(false);
  protected readonly feasibilityBusy = signal(false);
  protected readonly noteBusy = signal(false);

  protected readonly detailSelected = computed(() => {
    const detail = this.parcelDetail();
    return detail ? this.selection.isSelected(detail.id) : false;
  });

  onParcelClicked(id: string): void {
    this.parcelApi
      .getParcel(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (detail) => this.parcelDetail.set(detail),
        error: (err) => this.handleError(err),
      });
  }

  onToggleSelect(parcel: SelectedParcel): void {
    this.selection.toggle(parcel);
  }

  onRemove(id: string): void {
    this.selection.remove(id);
  }

  onClear(): void {
    this.selection.clear();
  }

  onCreate(name: string): void {
    this.errorMessage.set(null);
    this.creating.set(true);
    this.landUnitApi
      .create({ name, parcelIds: this.selection.selectedIds() })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (unit) => {
          this.landUnit.set(unit);
          this.selection.clear();
          this.creating.set(false);
        },
        error: (err) => {
          this.handleError(err);
          this.creating.set(false);
        },
      });
  }

  onComputeScore(): void {
    const id = this.landUnit()?.id;
    if (!id) return;
    this.runAndRefresh(this.scoring, this.landUnitApi.computeScore(id), id);
  }

  onComputeFeasibility(): void {
    const id = this.landUnit()?.id;
    if (!id) return;
    this.runAndRefresh(this.feasibilityBusy, this.landUnitApi.computeFeasibility(id), id);
  }

  onGenerateNote(): void {
    const id = this.landUnit()?.id;
    if (!id) return;
    this.runAndRefresh(this.noteBusy, this.landUnitApi.generateNote(id), id);
  }

  private runAndRefresh(busy: { set: (v: boolean) => void }, action$: Observable<unknown>, id: string): void {
    this.errorMessage.set(null);
    busy.set(true);
    action$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.refresh(id, busy),
      error: (err) => {
        this.handleError(err);
        busy.set(false);
      },
    });
  }

  private refresh(id: string, busy: { set: (v: boolean) => void }): void {
    this.landUnitApi
      .getById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (unit) => {
          this.landUnit.set(unit);
          busy.set(false);
        },
        error: (err) => {
          this.handleError(err);
          busy.set(false);
        },
      });
  }

  private handleError(error: unknown): void {
    if (error instanceof HttpErrorResponse) {
      const problem = error.error as ProblemDetails | undefined;
      let message = problem?.detail ?? problem?.title ?? `Erreur ${error.status}.`;
      if (problem?.breakingParcelIds?.length) {
        message += ` Parcelles qui rompent la continuité : ${problem.breakingParcelIds.length}.`;
      }
      if (problem?.errors) {
        const details = Object.values(problem.errors).flat().join(' ');
        if (details) message += ` ${details}`;
      }
      this.errorMessage.set(message);
    } else {
      this.errorMessage.set('Une erreur inattendue est survenue.');
    }
  }
}
