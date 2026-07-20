import { HttpClient } from '@angular/common/http';
import { effect, Injectable, signal } from '@angular/core';
import { LocalizationInfo } from '@shared/api-services/localization/models/localization-info';
import { ResultWithValue } from '@shared/models/result';

@Injectable({
  providedIn: 'root',
})
export class LocalizationService {
  localizationStrings = signal<LocalizationInfo[]>([]);
  private defaultCulture: string = 'en';
  private localKey: string = 'ticketSettings';
  public culture = signal<string>(null);

  constructor() {
    this.culture.set(this.getCurrentCulture());
    effect(() => {
      this.setupTicketSettings();
    });
  }

  private setupTicketSettings() {
    const value = {
      culture: this.culture(),
    };
    localStorage.setItem(this.localKey, JSON.stringify(value));
  }

  private getCurrentCulture(): string {
    const ticketSettings = localStorage.getItem(this.localKey);
    if (!ticketSettings) {
      return this.defaultCulture;
    }
    const setting = JSON.parse(ticketSettings);
    return setting?.culture ?? this.defaultCulture;
  }
}
