import { expect, test } from '@playwright/test';

/**
 * Parcours V0 de bout en bout : carte → sélection de deux parcelles adjacentes →
 * création d'une assiette → score → faisabilité → note.
 *
 * Pré-requis : la stack complète doit tourner (PostGIS + API seedée sur :5080,
 * frontend sur :4200). Les coordonnées de clic ciblent la grille de parcelles
 * de démonstration centrée dans la vue.
 */
test('crée une assiette, calcule le score, la faisabilité et génère la note', async ({ page }) => {
  await page.goto('/');
  await expect(page.locator('h1')).toContainText('Agrégateur foncier');

  await expect(page.getByTestId('map-container')).toBeVisible();

  // Les parcelles sont rendues comme des chemins SVG interactifs Leaflet, ordonnés par
  // référence cadastrale : les deux premiers (DEMO-0001 / DEMO-0002) sont des cellules
  // adjacentes de la grille de démonstration.
  const parcels = page.locator('.leaflet-interactive');
  await parcels.first().waitFor({ state: 'visible' });
  await parcels.nth(0).click();
  await parcels.nth(1).click();

  await expect(page.getByTestId('selection-list')).toBeVisible();

  await page.getByTestId('land-unit-name').fill('Assiette e2e Quartier Démonstration');
  await page.getByTestId('create-land-unit').click();

  // L'assiette est créée : le panneau d'analyse apparaît, sans bannière d'erreur.
  await expect(page.getByTestId('land-unit-panel')).toBeVisible();
  await expect(page.getByTestId('error-banner')).toHaveCount(0);

  await page.getByTestId('compute-score').click();
  await expect(page.getByTestId('score-panel')).toBeVisible();

  await page.getByTestId('compute-feasibility').click();
  await expect(page.getByTestId('feasibility-panel')).toBeVisible();

  await page.getByTestId('generate-note').click();
  await expect(page.getByTestId('opportunity-note')).toBeVisible();
  await expect(page.getByTestId('note-recommendation')).toBeVisible();
  await expect(page.getByTestId('print-note')).toBeVisible();
});
