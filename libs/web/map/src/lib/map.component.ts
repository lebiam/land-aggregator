import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  OnDestroy,
  effect,
  inject,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { ParcelApiService } from '@ws/api-client';
import type { Feature, Geometry } from 'geojson';
import * as L from 'leaflet';
import { ParcelSelectionService, SelectedParcel } from './parcel-selection.service';

interface ParcelProperties {
  id: string;
  cadastralReference: string;
  zoneCode: string;
  areaSquareMeters: number;
}

@Component({
  selector: 'la-map',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div #mapContainer class="la-map" data-testid="map-container"></div>
    @if (loading()) {
      <p class="la-map__status">Chargement des parcelles…</p>
    }
    @if (error()) {
      <p class="la-map__status la-map__status--error">{{ error() }}</p>
    }
  `,
  styles: [
    `
      :host {
        display: block;
        position: relative;
        height: 100%;
      }
      .la-map {
        height: 100%;
        width: 100%;
        min-height: 460px;
      }
      .la-map__status {
        position: absolute;
        top: 8px;
        left: 50%;
        transform: translateX(-50%);
        z-index: 500;
        margin: 0;
        padding: 4px 10px;
        background: rgba(255, 255, 255, 0.92);
        border-radius: 4px;
        font-size: 0.8rem;
      }
      .la-map__status--error {
        color: #b71c1c;
      }
    `,
  ],
})
export class MapComponent implements AfterViewInit, OnDestroy {
  private readonly parcelApi = inject(ParcelApiService);
  private readonly selection = inject(ParcelSelectionService);
  private readonly destroyRef = inject(DestroyRef);

  /** Emits the clicked parcel id so the page can load its detail card. */
  readonly parcelClicked = output<string>();

  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  private readonly container = viewChild.required<ElementRef<HTMLDivElement>>('mapContainer');
  private map?: L.Map;
  private geoLayer?: L.GeoJSON;

  constructor() {
    // Re-style parcels whenever the selection changes.
    effect(() => {
      const ids = new Set(this.selection.selectedIds());
      this.geoLayer?.eachLayer((layer) => {
        const feature = (layer as L.Layer & { feature?: Feature }).feature;
        const props = feature?.properties as ParcelProperties | undefined;
        if (props) {
          (layer as L.Path).setStyle(this.styleFor(ids.has(props.id)));
        }
      });
    });
  }

  ngAfterViewInit(): void {
    this.map = L.map(this.container().nativeElement, { center: [43.5, 1.36], zoom: 15 });
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '© contributeurs OpenStreetMap',
    }).addTo(this.map);
    this.loadParcels();
  }

  ngOnDestroy(): void {
    this.map?.remove();
  }

  private loadParcels(): void {
    this.loading.set(true);
    this.error.set(null);
    this.parcelApi
      .getParcels()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (collection) => {
          this.renderParcels(collection.features as Feature<Geometry, ParcelProperties>[]);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Impossible de charger les parcelles. Vérifiez que l’API est démarrée.');
          this.loading.set(false);
        },
      });
  }

  private renderParcels(features: Feature<Geometry, ParcelProperties>[]): void {
    if (!this.map) {
      return;
    }
    this.geoLayer?.remove();

    const selectedIds = new Set(this.selection.selectedIds());
    this.geoLayer = L.geoJSON(features as never, {
      style: (feature) =>
        this.styleFor(selectedIds.has((feature?.properties as ParcelProperties)?.id)),
      onEachFeature: (feature, layer) => {
        const props = feature.properties as ParcelProperties;
        layer.bindTooltip(`${props.cadastralReference} — ${props.zoneCode}`);
        layer.on('click', () => {
          this.selection.toggle(this.toSelectedParcel(props));
          this.parcelClicked.emit(props.id);
        });
      },
    }).addTo(this.map);

    if (features.length > 0) {
      this.map.fitBounds(this.geoLayer.getBounds(), { padding: [24, 24] });
    }
  }

  private toSelectedParcel(props: ParcelProperties): SelectedParcel {
    return {
      id: props.id,
      cadastralReference: props.cadastralReference,
      zoneCode: props.zoneCode,
      areaSquareMeters: props.areaSquareMeters,
    };
  }

  private styleFor(isSelected: boolean): L.PathOptions {
    return isSelected
      ? { color: '#1b5e20', weight: 2, fillColor: '#66bb6a', fillOpacity: 0.55 }
      : { color: '#37474f', weight: 1, fillColor: '#90a4ae', fillOpacity: 0.25 };
  }
}
