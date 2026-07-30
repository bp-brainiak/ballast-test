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

import { describe, it, expect, beforeEach, afterEach, vi } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { Injector } from '@angular/core';
import { ThemeService } from './theme.service';

describe('ThemeService', () => {
  let service: ThemeService;
  let storage: Record<string, string> = {};

  beforeEach(() => {
    storage = {};
    vi.stubGlobal('localStorage', {
      getItem: (key: string) => storage[key] ?? null,
      setItem: (key: string, value: string) => { storage[key] = value; },
      clear: () => { storage = {}; },
      removeItem: (key: string) => { delete storage[key]; },
    });
    document.documentElement.classList.remove('dark-theme');

    TestBed.configureTestingModule({
      providers: [ThemeService],
    });
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    document.documentElement.classList.remove('dark-theme');
  });

  function createServiceWithMatchMedia(matchesDark: boolean): ThemeService {
    vi.stubGlobal('matchMedia', (query: string) => ({
      matches: query.includes('dark') ? matchesDark : !matchesDark,
      media: query,
      onchange: null,
      addEventListener: vi.fn(),
      removeEventListener: vi.fn(),
      dispatchEvent: vi.fn(),
    }));
    const injector = Injector.create({
      providers: [{ provide: ThemeService, useClass: ThemeService }],
      parent: TestBed.inject(Injector),
    });
    const svc = injector.get(ThemeService);
    TestBed.flushEffects();
    return svc;
  }

  it('should default to system dark preference when no stored value', () => {
    const svc = createServiceWithMatchMedia(true);
    expect(svc.isDark()).toBe(true);
    expect(document.documentElement.classList.contains('dark-theme')).toBe(true);
  });

  it('should default to light when system prefers light', () => {
    const svc = createServiceWithMatchMedia(false);
    expect(svc.isDark()).toBe(false);
    expect(document.documentElement.classList.contains('dark-theme')).toBe(false);
  });

  it('should read stored dark preference', () => {
    storage['ballast-theme'] = 'dark';
    const svc = createServiceWithMatchMedia(false);
    expect(svc.isDark()).toBe(true);
  });

  it('should read stored light preference', () => {
    storage['ballast-theme'] = 'light';
    const svc = createServiceWithMatchMedia(true);
    expect(svc.isDark()).toBe(false);
  });

  it('should toggle from dark to light', () => {
    const svc = createServiceWithMatchMedia(true);
    svc.isDark.set(true);
    svc.toggle();
    TestBed.flushEffects();
    expect(svc.isDark()).toBe(false);
    expect(document.documentElement.classList.contains('dark-theme')).toBe(false);
    expect(storage['ballast-theme']).toBe('light');
  });

  it('should toggle from light to dark', () => {
    const svc = createServiceWithMatchMedia(false);
    svc.isDark.set(false);
    svc.toggle();
    TestBed.flushEffects();
    expect(svc.isDark()).toBe(true);
    expect(document.documentElement.classList.contains('dark-theme')).toBe(true);
    expect(storage['ballast-theme']).toBe('dark');
  });
});
