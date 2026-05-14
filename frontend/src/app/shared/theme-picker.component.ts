import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ThemeService } from '../core/theme.service';

@Component({
  selector: 'app-theme-picker',
  imports: [CommonModule, FormsModule],
  template: `
    <label class="theme-picker">
      <span>Theme</span>
      <select
        [ngModel]="themeService.activeTheme()"
        (ngModelChange)="themeService.setTheme($event)">
        <option *ngFor="let theme of themeService.themes" [ngValue]="theme.name">
          {{ theme.label }}
        </option>
      </select>
    </label>
  `,
  styleUrl: './theme-picker.component.css',
})
export class ThemePickerComponent {
  readonly themeService = inject(ThemeService);
}
