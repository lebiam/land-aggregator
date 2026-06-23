import { ChangeDetectionStrategy, Component, input } from '@angular/core';

export const GENERAL_DISCLAIMER =
  "Cette application fournit une pré-analyse indicative fondée sur des données et règles " +
  "simplifiées. Elle ne remplace pas une étude d'urbanisme, une validation réglementaire, une " +
  "analyse cadastrale officielle, une étude architecturale, une étude financière ou une décision " +
  "d'investissement. Les données affichées sont fictives.";

@Component({
  selector: 'la-disclaimer-banner',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="la-disclaimer" role="note" aria-label="Avertissement">
      <span class="la-disclaimer__icon" aria-hidden="true">⚠️</span>
      <span>{{ text() }}</span>
    </div>
  `,
  styles: [
    `
      .la-disclaimer {
        display: flex;
        gap: 0.5rem;
        align-items: flex-start;
        padding: 0.6rem 0.85rem;
        background: #fff8e1;
        border: 1px solid #ffe082;
        border-radius: 6px;
        color: #5d4037;
        font-size: 0.82rem;
        line-height: 1.35;
      }
      .la-disclaimer__icon {
        flex: 0 0 auto;
      }
    `,
  ],
})
export class DisclaimerBannerComponent {
  readonly text = input<string>(GENERAL_DISCLAIMER);
}
