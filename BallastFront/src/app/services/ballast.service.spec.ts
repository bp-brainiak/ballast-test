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

import { describe, it, expect, beforeEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { BallastService } from './ballast.service';
import { BallastRecord } from '../models/ballast-record';

describe('BallastService', () => {
  let service: BallastService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(BallastService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should create the service', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all records via GET', () => {
    const mockRecords: BallastRecord[] = [
      {
        id: 1,
        lesserValue: -10,
        upperValue: 20,
        emailAddress: 'test@example.com',
        recordedAt: '2026-07-30T00:00:00Z',
      },
    ];

    let result: BallastRecord[] | undefined;
    service.getAll().subscribe((data) => (result = data));

    const req = httpMock.expectOne('/api/ballast');
    expect(req.request.method).toBe('GET');
    req.flush(mockRecords);

    expect(result).toEqual(mockRecords);
  });

  it('should fetch a single record by id via GET', () => {
    const mockRecord: BallastRecord = {
      id: 1,
      lesserValue: -5,
      upperValue: 10,
      emailAddress: null,
      recordedAt: '2026-07-30T00:00:00Z',
    };

    let result: BallastRecord | undefined;
    service.getById(1).subscribe((data) => (result = data));

    const req = httpMock.expectOne('/api/ballast/1');
    expect(req.request.method).toBe('GET');
    req.flush(mockRecord);

    expect(result).toEqual(mockRecord);
  });

  it('should create a record via POST', () => {
    const request = {
      lesserValue: -5,
      upperValue: 10,
      emailAddress: 'new@example.com',
    };

    let result: number | undefined;
    service.create(request).subscribe((data) => (result = data));

    const req = httpMock.expectOne('/api/ballast');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(42);

    expect(result).toBe(42);
  });

  it('should update a record via PUT', () => {
    const request = {
      lesserValue: -3,
      upperValue: 15,
      emailAddress: 'updated@example.com',
    };

    let completed = false;
    service.update(1, request).subscribe(() => (completed = true));

    const req = httpMock.expectOne('/api/ballast/1');
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(request);
    req.flush(null);

    expect(completed).toBe(true);
  });

  it('should delete a record via DELETE', () => {
    let completed = false;
    service.delete(1).subscribe(() => (completed = true));

    const req = httpMock.expectOne('/api/ballast/1');
    expect(req.request.method).toBe('DELETE');
    req.flush(null);

    expect(completed).toBe(true);
  });
});
