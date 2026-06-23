import { TestBed } from '@angular/core/testing';
import { DisclaimerBannerComponent, GENERAL_DISCLAIMER } from './disclaimer-banner.component';

describe('DisclaimerBannerComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [DisclaimerBannerComponent] }).compileComponents();
  });

  it('shows the general disclaimer by default', () => {
    const fixture = TestBed.createComponent(DisclaimerBannerComponent);
    fixture.detectChanges();
    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('pré-analyse indicative');
    expect(GENERAL_DISCLAIMER.length).toBeGreaterThan(0);
  });
});
