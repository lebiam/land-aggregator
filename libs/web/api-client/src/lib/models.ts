import type { FeatureCollection, Geometry } from 'geojson';

/** Bounding box in WGS84 (lon/lat). */
export interface BBox {
  minLon: number;
  minLat: number;
  maxLon: number;
  maxLat: number;
}

export type ParcelFeatureCollection = FeatureCollection;

export interface NeighborDto {
  parcelId: string;
  cadastralReference: string;
  relationType: string;
  sharedBoundaryMeters: number | null;
}

export interface DataProvenanceDto {
  dataSetVersionId: string;
  sourceName: string;
  sourceVersion: string;
  importedAt: string;
  status: string;
}

export interface ParcelDetailDto {
  id: string;
  cadastralReference: string;
  cityCode: string;
  cityName: string;
  section: string;
  number: string;
  address: string | null;
  areaSquareMeters: number;
  zoneCode: string;
  currentBuildingFootprintSquareMeters: number | null;
  geometry: Geometry;
  provenance: DataProvenanceDto | null;
  neighbors: NeighborDto[];
}

export interface LandUnitParcelDto {
  id: string;
  cadastralReference: string;
  areaSquareMeters: number;
  zoneCode: string;
  cityName: string;
}

export interface ScoreDto {
  id: string;
  landUnitId: string;
  globalScore: number;
  urbanPlanningScore: number;
  geometryScore: number;
  locationScore: number;
  parcelAssemblyScore: number;
  financialPotentialScore: number;
  riskScore: number;
  explanation: string;
  calculationVersion: string;
  inputsSnapshotJson: string;
  warnings: string[];
  createdAt: string;
}

export interface FeasibilityScenarioDto {
  id: string;
  landUnitId: string;
  estimatedBuildableFloorAreaSquareMeters: number;
  estimatedHousingCount: number;
  estimatedParkingCount: number;
  riskLevel: string;
  assumptionsJson: string;
  calculationVersion: string;
  warnings: string[];
  createdAt: string;
}

export interface NoteDataProvenance {
  sourceName: string;
  sourceVersion: string;
  importedAt: string;
}

export interface OpportunityNoteDto {
  id: string;
  landUnitId: string;
  title: string;
  summary: string;
  strengths: string[];
  weaknesses: string[];
  risks: string[];
  assumptions: string[];
  provenance: NoteDataProvenance | null;
  recommendation: string;
  disclaimer: string;
  generatedAt: string;
  generatorVersion: string;
}

export interface LandUnitDetailDto {
  id: string;
  name: string;
  status: string;
  totalAreaSquareMeters: number;
  parcelCount: number;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
  geometry: Geometry;
  parcels: LandUnitParcelDto[];
  latestScore: ScoreDto | null;
  latestFeasibility: FeasibilityScenarioDto | null;
  latestNote: OpportunityNoteDto | null;
}

export interface LandUnitSummaryDto {
  id: string;
  name: string;
  status: string;
  totalAreaSquareMeters: number;
  parcelCount: number;
  createdAt: string;
  latestGlobalScore: number | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  total: number;
}

export interface CreateLandUnitRequest {
  name: string;
  parcelIds: string[];
}

/** RFC 7807 ProblemDetails, with the API's optional extensions. */
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  errors?: Record<string, string[]>;
  breakingParcelIds?: string[];
}
