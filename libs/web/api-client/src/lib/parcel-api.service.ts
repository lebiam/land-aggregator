import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api-client.providers';
import type { BBox, NeighborDto, ParcelDetailDto, ParcelFeatureCollection } from './models';

@Injectable({ providedIn: 'root' })
export class ParcelApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  getParcels(bbox?: BBox, zoneCode?: string, cityCode?: string): Observable<ParcelFeatureCollection> {
    let params = new HttpParams();
    if (bbox) {
      params = params.set('bbox', `${bbox.minLon},${bbox.minLat},${bbox.maxLon},${bbox.maxLat}`);
    }
    if (zoneCode) {
      params = params.set('zoneCode', zoneCode);
    }
    if (cityCode) {
      params = params.set('cityCode', cityCode);
    }
    return this.http.get<ParcelFeatureCollection>(`${this.baseUrl}/api/parcels`, { params });
  }

  getParcel(id: string): Observable<ParcelDetailDto> {
    return this.http.get<ParcelDetailDto>(`${this.baseUrl}/api/parcels/${id}`);
  }

  getNeighbors(id: string): Observable<NeighborDto[]> {
    return this.http.get<NeighborDto[]>(`${this.baseUrl}/api/parcels/${id}/neighbors`);
  }
}
