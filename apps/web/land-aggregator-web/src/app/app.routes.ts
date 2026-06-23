import { Route } from '@angular/router';
import { MapPageComponent } from './map-page/map-page.component';

export const appRoutes: Route[] = [
  { path: '', component: MapPageComponent, title: 'Agrégateur foncier — Carte des opportunités' },
];
