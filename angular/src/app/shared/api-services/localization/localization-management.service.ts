import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ResultWithValue } from '@shared/models/result';
import { LocalizationInfo } from './models/localization-info';

@Injectable({
  providedIn: 'root',
})
export class LocalizationManagementService {
  constructor(private readonly httpClient: HttpClient) {}

  getLocalizationStrings(culture: string) {
    const url: string = `https://localhost:7287/api/Localization/${culture}`;
    return this.httpClient.get<ResultWithValue<LocalizationInfo[]>>(url);
  }
}
