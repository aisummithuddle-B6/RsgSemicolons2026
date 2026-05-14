import { Injectable, signal } from '@angular/core';

export type ThemeName =
  | 'corporate'
  | 'vibrant-colorful'
  | 'sober'
  | 'fresh'
  | 'retro'
  | 'midnight-professional'
  | 'sandstone'
  | 'forest-ledger'
  | 'sunset-ops'
  | 'ice-glass';

export interface ThemeDefinition {
  name: ThemeName;
  label: string;
}

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly storageKey = 'rmis.phase1.theme';

  readonly themes: ThemeDefinition[] = [
    { name: 'corporate', label: 'Corporate' },
    { name: 'vibrant-colorful', label: 'Vibrant Colorful' },
    { name: 'sober', label: 'Sober' },
    { name: 'fresh', label: 'Fresh' },
    { name: 'retro', label: 'Retro' },
    { name: 'midnight-professional', label: 'Midnight Professional' },
    { name: 'sandstone', label: 'Sandstone' },
    { name: 'forest-ledger', label: 'Forest Ledger' },
    { name: 'sunset-ops', label: 'Sunset Ops' },
    { name: 'ice-glass', label: 'Ice Glass' },
  ];

  readonly activeTheme = signal<ThemeName>('corporate');

  constructor() {
    const stored = localStorage.getItem(this.storageKey) as ThemeName | null;
    this.setTheme(stored && this.themes.some((theme) => theme.name === stored) ? stored : 'corporate');
  }

  setTheme(theme: ThemeName): void {
    this.activeTheme.set(theme);
    document.documentElement.setAttribute('data-theme', theme);
    localStorage.setItem(this.storageKey, theme);
  }
}
