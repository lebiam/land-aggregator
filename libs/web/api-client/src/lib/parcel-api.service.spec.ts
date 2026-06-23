import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from './api-client.providers';
import { ParcelApiService } from './parcel-api.service';

describe('ParcelApiService', () => {
  let service: ParcelApiService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: 'http://test' },
        ParcelApiService,
      ],
    });
    service = TestBed.inject(ParcelApiService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('requests parcels with a bbox query parameter', () => {
    service.getParcels({ minLon: 1, minLat: 2, maxLon: 3, maxLat: 4 }).subscribe();

    const req = httpMock.expectOne((r) => r.url === 'http://test/api/parcels');
    expect(req.request.params.get('bbox')).toBe('1,2,3,4');
    req.flush({ type: 'FeatureCollection', features: [] });
  });

  it('requests a single parcel by id', () => {
    service.getParcel('abc').subscribe();
    const req = httpMock.expectOne('http://test/api/parcels/abc');
    expect(req.request.method).toBe('GET');
    req.flush({});
  });
});
