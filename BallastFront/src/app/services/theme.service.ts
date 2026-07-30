// (c) 2026 Ulises Ruz Puga
// This file is part of BallastTest.
// 
// BallastTest is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// BallastTest is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.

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
