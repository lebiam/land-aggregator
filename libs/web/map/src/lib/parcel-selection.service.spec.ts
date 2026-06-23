import { TestBed } from '@angular/core/testing';
import { ParcelSelectionService } from './parcel-selection.service';

describe('ParcelSelectionService', () => {
  let service: ParcelSelectionService;

  const parcel = (id: string) => ({ id, cadastralReference: id, zoneCode: 'UA', areaSquareMeters: 1000 });

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ParcelSelectionService);
  });

  it('toggles a parcel into and out of the selection', () => {
    service.toggle(parcel('a'));
    expect(service.isSelected('a')).toBe(true);
    expect(service.count()).toBe(1);

    service.toggle(parcel('a'));
    expect(service.isSelected('a')).toBe(false);
    expect(service.count()).toBe(0);
  });

  it('tracks multiple parcels and exposes ids', () => {
    service.toggle(parcel('a'));
    service.toggle(parcel('b'));
    expect(service.selectedIds().sort()).toEqual(['a', 'b']);
    expect(service.hasSelection()).toBe(true);
  });

  it('clears the selection', () => {
    service.toggle(parcel('a'));
    service.clear();
    expect(service.count()).toBe(0);
    expect(service.hasSelection()).toBe(false);
  });
});
