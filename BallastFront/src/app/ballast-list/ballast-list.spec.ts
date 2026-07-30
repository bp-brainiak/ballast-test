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

import { describe, it, expect, beforeEach, vi } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { MatDialog } from '@angular/material/dialog';
import { BallastList } from './ballast-list';
import { BallastRecord } from '../models/ballast-record';

const mockDialogRef = {
  afterClosed: vi.fn().mockReturnValue({ subscribe: vi.fn() }),
};

const mockDialog = {
  open: vi.fn().mockReturnValue(mockDialogRef),
};

describe('BallastList', () => {
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    vi.clearAllMocks();
    await TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: MatDialog, useValue: mockDialog },
      ],
    })
      .overrideComponent(BallastList, {
        set: {
          template: '',
          templateUrl: undefined,
          styleUrl: undefined,
          imports: [],
        },
      })
      .compileComponents();
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should show loading initially and then stop', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    expect(fixture.componentInstance.isLoading()).toBe(true);

    const req = httpMock.expectOne('/api/ballast');
    req.flush([]);
    fixture.detectChanges();

    expect(fixture.componentInstance.isLoading()).toBe(false);
  });

  it('should populate records after fetch', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    const records: BallastRecord[] = [
      {
        id: 1,
        lesserValue: -10,
        upperValue: 20,
        emailAddress: 'test@example.com',
        recordedAt: '2026-07-30T12:00:00Z',
      },
    ];

    const req = httpMock.expectOne('/api/ballast');
    req.flush(records);
    fixture.detectChanges();

    expect(fixture.componentInstance.records()).toEqual(records);
    expect(fixture.componentInstance.hasData()).toBe(true);
  });

  it('should show empty state when no records', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    const req = httpMock.expectOne('/api/ballast');
    req.flush([]);
    fixture.detectChanges();

    expect(fixture.componentInstance.hasData()).toBe(false);
  });

  it('should set error message on failed fetch', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    const req = httpMock.expectOne('/api/ballast');
    req.flush('Server Error', { status: 500, statusText: 'Internal Server Error' });
    fixture.detectChanges();

    expect(fixture.componentInstance.errorMessage()).toContain('Http failure response');
  });

  it('should open create dialog', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    httpMock.expectOne('/api/ballast').flush([]);
    fixture.detectChanges();

    fixture.componentInstance.openCreate();
    expect(mockDialog.open).toHaveBeenCalled();
  });

  it('should open edit dialog', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    const record: BallastRecord = {
      id: 1,
      lesserValue: -5,
      upperValue: 10,
      emailAddress: null,
      recordedAt: '2026-07-30T00:00:00Z',
    };

    const req = httpMock.expectOne('/api/ballast');
    req.flush([record]);
    fixture.detectChanges();

    fixture.componentInstance.openEdit(record);
    expect(mockDialog.open).toHaveBeenCalled();
  });

  it('should delete record when confirmed', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    const record: BallastRecord = {
      id: 1,
      lesserValue: -5,
      upperValue: 10,
      emailAddress: null,
      recordedAt: '2026-07-30T00:00:00Z',
    };

    const req = httpMock.expectOne('/api/ballast');
    req.flush([record]);
    fixture.detectChanges();

    vi.spyOn(window, 'confirm').mockReturnValue(true);

    fixture.componentInstance.deleteRecord(record);

    const deleteReq = httpMock.expectOne('/api/ballast/1');
    expect(deleteReq.request.method).toBe('DELETE');
    deleteReq.flush(null);
    fixture.detectChanges();

    const refreshReq = httpMock.expectOne('/api/ballast');
    refreshReq.flush([]);
    fixture.detectChanges();

    expect(fixture.componentInstance.hasData()).toBe(false);
  });

  it('should not delete record when cancelled', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    const record: BallastRecord = {
      id: 1,
      lesserValue: -5,
      upperValue: 10,
      emailAddress: null,
      recordedAt: '2026-07-30T00:00:00Z',
    };

    const req = httpMock.expectOne('/api/ballast');
    req.flush([record]);
    fixture.detectChanges();

    vi.spyOn(window, 'confirm').mockReturnValue(false);

    fixture.componentInstance.deleteRecord(record);

    httpMock.expectNone('/api/ballast/1');
  });

  it('should set error message on failed delete', () => {
    const fixture = TestBed.createComponent(BallastList);
    fixture.detectChanges();

    const record: BallastRecord = {
      id: 1,
      lesserValue: -5,
      upperValue: 10,
      emailAddress: null,
      recordedAt: '2026-07-30T00:00:00Z',
    };

    const req = httpMock.expectOne('/api/ballast');
    req.flush([record]);
    fixture.detectChanges();

    vi.spyOn(window, 'confirm').mockReturnValue(true);

    fixture.componentInstance.deleteRecord(record);

    const deleteReq = httpMock.expectOne('/api/ballast/1');
    deleteReq.flush('Server Error', { status: 500, statusText: 'Internal Server Error' });
    fixture.detectChanges();

    expect(fixture.componentInstance.errorMessage()).toContain('Http failure response');
  });
});
