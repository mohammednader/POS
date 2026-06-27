import { Injectable, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

const STORAGE_KEY = 'pos.lang';
export type AppLang = 'en' | 'ar';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  readonly currentLang = signal<AppLang>('en');
  readonly isRtl = signal(false);

  constructor(private translate: TranslateService) {}

  init(): void {
    this.translate.addLangs(['en', 'ar']);
    this.translate.setDefaultLang('en');

    const saved = (typeof localStorage !== 'undefined' && localStorage.getItem(STORAGE_KEY)) as AppLang | null;
    const browser = (this.translate.getBrowserLang() ?? 'en') as AppLang;
    const initial: AppLang = saved ?? (['en', 'ar'].includes(browser) ? browser : 'en');
    this.use(initial);
  }

  use(lang: AppLang): void {
    this.translate.use(lang);
    this.currentLang.set(lang);
    this.isRtl.set(lang === 'ar');
    if (typeof document !== 'undefined') {
      document.documentElement.lang = lang;
      document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
    }
    if (typeof localStorage !== 'undefined') localStorage.setItem(STORAGE_KEY, lang);
  }

  toggle(): void {
    this.use(this.currentLang() === 'en' ? 'ar' : 'en');
  }
}
