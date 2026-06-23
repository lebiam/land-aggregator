import { Injectable, computed, signal } from '@angular/core';

export interface SelectedParcel {
  id: string;
  cadastralReference: string;
  zoneCode: string;
  areaSquareMeters: number;
}

/** Holds the current parcel selection as signals. No business logic — selection state only. */
@Injectable({ providedIn: 'root' })
export class ParcelSelectionService {
  private readonly _selected = signal<ReadonlyMap<string, SelectedParcel>>(new Map());

  readonly selected = computed(() => Array.from(this._selected().values()));
  readonly selectedIds = computed(() => Array.from(this._selected().keys()));
  readonly count = computed(() => this._selected().size);
  readonly hasSelection = computed(() => this._selected().size > 0);

  isSelected(id: string): boolean {
    return this._selected().has(id);
  }

  toggle(parcel: SelectedParcel): void {
    const next = new Map(this._selected());
    if (next.has(parcel.id)) {
      next.delete(parcel.id);
    } else {
      next.set(parcel.id, parcel);
    }
    this._selected.set(next);
  }

  remove(id: string): void {
    const next = new Map(this._selected());
    next.delete(id);
    this._selected.set(next);
  }

  clear(): void {
    this._selected.set(new Map());
  }
}
