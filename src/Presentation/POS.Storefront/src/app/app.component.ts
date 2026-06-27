import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from './shared/header/header.component';
import { FooterComponent } from './shared/footer/footer.component';
import { LanguageService } from './core/services/language.service';

@Component({
  selector: 'shop-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, HeaderComponent, FooterComponent],
  template: `
    <div [class.rtl]="lang.isRtl()" class="app">
      <shop-header />
      <main><router-outlet /></main>
      <shop-footer />
    </div>
  `,
  styles: [`
    .app { display: flex; flex-direction: column; min-height: 100vh; }
    main { flex: 1; }
  `]
})
export class AppComponent {
  protected readonly lang = inject(LanguageService);
}
