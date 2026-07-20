import { TestBed } from '@angular/core/testing';

import { LocalizationManagementService } from './localization-management.service';

describe('LocalizationManagementService', () => {
  let service: LocalizationManagementService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LocalizationManagementService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
