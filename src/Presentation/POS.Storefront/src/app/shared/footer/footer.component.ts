import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'shop-footer',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  template: `
    <footer>
      <div class="container grid">
        <div>
          <h4>{{ 'footer.about' | translate }}</h4>
          <a>{{ 'footer.about' | translate }}</a>
          <a>{{ 'footer.careers' | translate }}</a>
          <a>{{ 'footer.contact' | translate }}</a>
        </div>
        <div>
          <h4>{{ 'footer.help' | translate }}</h4>
          <a>{{ 'footer.help' | translate }}</a>
          <a>{{ 'footer.shipping' | translate }}</a>
          <a>{{ 'footer.returns' | translate }}</a>
        </div>
        <div>
          <h4>Legal</h4>
          <a>{{ 'footer.terms' | translate }}</a>
          <a>{{ 'footer.privacy' | translate }}</a>
        </div>
        <div>
          <h4>{{ 'footer.newsletter' | translate }}</h4>
          <div class="newsletter">
            <input type="email" placeholder="email@example.com"/>
            <button class="btn-primary">{{ 'footer.subscribe' | translate }}</button>
          </div>
          <div class="social">
            <span>{{ 'footer.follow' | translate }}:</span>
            <a aria-label="Facebook">📘</a>
            <a aria-label="Instagram">📷</a>
            <a aria-label="Twitter">🐦</a>
            <a aria-label="YouTube">📺</a>
          </div>
        </div>
      </div>
      <div class="copyright">
        <div class="container">{{ 'footer.copyright' | translate }}</div>
      </div>
    </footer>
  `,
  styles: [`
    footer { background: var(--tr-white); border-top: 1px solid var(--tr-border); margin-top: 40px; }
    .grid {
      display: grid;
      grid-template-columns: repeat(4, 1fr);
      gap: 32px;
      padding: 40px 16px;
    }
    h4 { font-size: 14px; font-weight: 700; margin-bottom: 12px; color: var(--tr-text); }
    a { display: block; padding: 4px 0; font-size: 13px; color: var(--tr-subtext); cursor: pointer; &:hover { color: var(--tr-primary); } }
    .newsletter { display: flex; gap: 8px; margin-bottom: 16px; }
    .newsletter input { flex: 1; }
    .newsletter button { padding: 10px 16px; }
    .social { display: flex; gap: 12px; align-items: center; font-size: 13px; color: var(--tr-subtext); }
    .social a { font-size: 22px; display: inline; padding: 0; }
    .copyright {
      background: var(--tr-dark); color: #ccc;
      padding: 14px 0; font-size: 12px; text-align: center;
    }
    @media (max-width: 768px) { .grid { grid-template-columns: 1fr 1fr; } }
  `]
})
export class FooterComponent {}
