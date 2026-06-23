import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api-client.providers';
import type {
  CreateLandUnitRequest,
  FeasibilityScenarioDto,
  LandUnitDetailDto,
  LandUnitSummaryDto,
  OpportunityNoteDto,
  PagedResult,
  ScoreDto,
} from './models';

@Injectable({ providedIn: 'root' })
export class LandUnitApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  private get root(): string {
    return `${this.baseUrl}/api/land-units`;
  }

  create(request: CreateLandUnitRequest): Observable<LandUnitDetailDto> {
    return this.http.post<LandUnitDetailDto>(this.root, request);
  }

  list(filter?: { status?: string; minScore?: number; maxScore?: number; page?: number; pageSize?: number }):
    Observable<PagedResult<LandUnitSummaryDto>> {
    let params = new HttpParams();
    if (filter?.status) params = params.set('status', filter.status);
    if (filter?.minScore != null) params = params.set('minScore', filter.minScore);
    if (filter?.maxScore != null) params = params.set('maxScore', filter.maxScore);
    if (filter?.page != null) params = params.set('page', filter.page);
    if (filter?.pageSize != null) params = params.set('pageSize', filter.pageSize);
    return this.http.get<PagedResult<LandUnitSummaryDto>>(this.root, { params });
  }

  getById(id: string): Observable<LandUnitDetailDto> {
    return this.http.get<LandUnitDetailDto>(`${this.root}/${id}`);
  }

  updateStatus(id: string, status: string): Observable<LandUnitDetailDto> {
    return this.http.patch<LandUnitDetailDto>(`${this.root}/${id}/status`, { status });
  }

  computeScore(id: string): Observable<ScoreDto> {
    return this.http.post<ScoreDto>(`${this.root}/${id}/score`, {});
  }

  getLatestScore(id: string): Observable<ScoreDto> {
    return this.http.get<ScoreDto>(`${this.root}/${id}/scores/latest`);
  }

  computeFeasibility(id: string): Observable<FeasibilityScenarioDto> {
    return this.http.post<FeasibilityScenarioDto>(`${this.root}/${id}/feasibility`, {});
  }

  getLatestFeasibility(id: string): Observable<FeasibilityScenarioDto> {
    return this.http.get<FeasibilityScenarioDto>(`${this.root}/${id}/feasibility/latest`);
  }

  generateNote(id: string): Observable<OpportunityNoteDto> {
    return this.http.post<OpportunityNoteDto>(`${this.root}/${id}/opportunity-note`, {});
  }

  getLatestNote(id: string): Observable<OpportunityNoteDto> {
    return this.http.get<OpportunityNoteDto>(`${this.root}/${id}/opportunity-note/latest`);
  }
}
