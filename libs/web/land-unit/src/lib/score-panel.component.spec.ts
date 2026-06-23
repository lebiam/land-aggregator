import { TestBed } from '@angular/core/testing';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import type { ScoreDto } from '@ws/api-client';
import { ScorePanelComponent } from './score-panel.component';

const score: ScoreDto = {
  id: 's1',
  landUnitId: 'lu1',
  globalScore: 84,
  urbanPlanningScore: 90,
  geometryScore: 90,
  locationScore: 60,
  parcelAssemblyScore: 90,
  financialPotentialScore: 90,
  riskScore: 60,
  explanation: 'Score global 84/100. Points positifs : zonage UA.',
  calculationVersion: 'score-v0.1.0',
  inputsSnapshotJson: '{}',
  warnings: ['Score de localisation provisoire.'],
  createdAt: new Date().toISOString(),
};

describe('ScorePanelComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ScorePanelComponent],
      providers: [provideAnimationsAsync()],
    }).compileComponents();
  });

  it('displays the global score and component breakdown', () => {
    const fixture = TestBed.createComponent(ScorePanelComponent);
    fixture.componentRef.setInput('score', score);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('84');
    expect(text).toContain('Complexité parcellaire');
    expect(text).toContain('Potentiel économique indicatif');
  });

  it('renders nothing when no score is provided', () => {
    const fixture = TestBed.createComponent(ScorePanelComponent);
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).querySelector('[data-testid="score-panel"]')).toBeNull();
  });
});
