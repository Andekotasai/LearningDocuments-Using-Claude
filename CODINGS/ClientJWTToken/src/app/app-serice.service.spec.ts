import { TestBed } from '@angular/core/testing';

import { AppSericeService } from './app-serice.service';

describe('AppSericeService', () => {
  let service: AppSericeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(AppSericeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
