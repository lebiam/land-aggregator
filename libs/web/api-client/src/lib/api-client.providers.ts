import { InjectionToken, EnvironmentProviders, makeEnvironmentProviders } from '@angular/core';

/** Base URL of the Land Aggregator API. */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL');

export function provideApiClient(baseUrl: string): EnvironmentProviders {
  return makeEnvironmentProviders([{ provide: API_BASE_URL, useValue: baseUrl }]);
}
