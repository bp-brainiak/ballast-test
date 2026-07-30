import { effect, Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ThemeService {
  private readonly storageKey = 'ballast-theme';
  private readonly darkClass = 'dark-theme';

  readonly isDark = signal(this.loadPreference());

  constructor() {
    effect(() => {
      const dark = this.isDark();
      const html = document.documentElement;
      if (dark) {
        html.classList.add(this.darkClass);
      } else {
        html.classList.remove(this.darkClass);
      }
      localStorage.setItem(this.storageKey, dark ? 'dark' : 'light');
    });
  }

  toggle(): void {
    this.isDark.update((v) => !v);
  }

  private loadPreference(): boolean {
    const stored = localStorage.getItem(this.storageKey);
    if (stored === 'dark') return true;
    if (stored === 'light') return false;
    // Default to system preference
    return window.matchMedia('(prefers-color-scheme: dark)').matches;
  }
}
