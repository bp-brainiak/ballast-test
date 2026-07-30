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
import { FormBuilder } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { BallastForm, BallastFormData } from './ballast-form';

const mockDialogRef = {
  close: vi.fn(),
};

describe('BallastForm', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        FormBuilder,
        { provide: MatDialogRef, useValue: mockDialogRef },
        { provide: MAT_DIALOG_DATA, useValue: {} as BallastFormData },
      ],
    })
      .overrideComponent(BallastForm, {
        set: { template: '', imports: [] },
      })
      .compileComponents();
  });

  it('should create in create mode', () => {
    const fixture = TestBed.createComponent(BallastForm);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    expect(component).toBeTruthy();
    expect(component.isEdit()).toBe(false);
    expect(component.dialogTitle()).toBe('Create Ballast Record');
  });

  it('should create in edit mode when record provided', () => {
    TestBed.overrideProvider(MAT_DIALOG_DATA, {
      useValue: {
        record: {
          id: 1,
          lesserValue: -10,
          upperValue: 20,
          emailAddress: 'a@b.com',
          recordedAt: '2026-07-30T00:00:00Z',
        },
      } as BallastFormData,
    });

    const fixture = TestBed.createComponent(BallastForm);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    expect(component.isEdit()).toBe(true);
    expect(component.dialogTitle()).toBe('Edit Ballast Record');
    expect(component.form.value.lesserValue).toBe(-10);
    expect(component.form.value.upperValue).toBe(20);
    expect(component.form.value.emailAddress).toBe('a@b.com');
  });

  it('should validate lesserValue must be <= 0', () => {
    const fixture = TestBed.createComponent(BallastForm);
    fixture.detectChanges();
    const component = fixture.componentInstance;

    component.form.patchValue({ lesserValue: 5 });
    fixture.detectChanges();

    expect(component.form.valid).toBe(false);
    expect(component.form.get('lesserValue')?.hasError('lesserThanOrEqualToZero')).toBe(true);
  });

  it('should validate lesserValue passes when <= 0', () => {
    const fixture = TestBed.createComponent(BallastForm);
    fixture.detectChanges();
    const component = fixture.componentInstance;

    component.form.patchValue({ lesserValue: -5, upperValue: 10 });
    fixture.detectChanges();

    expect(component.form.get('lesserValue')?.hasError('lesserThanOrEqualToZero')).toBe(false);
    expect(component.form.valid).toBe(true);
  });

  it('should validate upperValue must be >= 0', () => {
    const fixture = TestBed.createComponent(BallastForm);
    fixture.detectChanges();
    const component = fixture.componentInstance;

    component.form.patchValue({ upperValue: -1 });
    fixture.detectChanges();

    expect(component.form.valid).toBe(false);
    expect(component.form.get('upperValue')?.hasError('greaterThanOrEqualToZero')).toBe(true);
  });

  it('should validate upperValue passes when >= 0', () => {
    const fixture = TestBed.createComponent(BallastForm);
    fixture.detectChanges();
    const component = fixture.componentInstance;

    component.form.patchValue({ lesserValue: -2, upperValue: 0 });
    fixture.detectChanges();

    expect(component.form.get('upperValue')?.hasError('greaterThanOrEqualToZero')).toBe(false);
    expect(component.form.valid).toBe(true);
  });

  it('should close dialog with form data on submit', () => {
    const fixture = TestBed.createComponent(BallastForm);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.patchValue({
      lesserValue: -5,
      upperValue: 15,
      emailAddress: 'user@test.com',
    });
    fixture.detectChanges();

    component.submit();

    expect(mockDialogRef.close).toHaveBeenCalledWith({
      lesserValue: -5,
      upperValue: 15,
      emailAddress: 'user@test.com',
    });
  });

  it('should close dialog with null email when email is empty', () => {
    const fixture = TestBed.createComponent(BallastForm);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.patchValue({
      lesserValue: -1,
      upperValue: 1,
      emailAddress: '',
    });
    fixture.detectChanges();

    component.submit();

    expect(mockDialogRef.close).toHaveBeenCalledWith({
      lesserValue: -1,
      upperValue: 1,
      emailAddress: null,
    });
  });

  it('should close dialog without data on cancel', () => {
    const fixture = TestBed.createComponent(BallastForm);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.cancel();

    expect(mockDialogRef.close).toHaveBeenCalledTimes(1);
    expect(mockDialogRef.close.mock.calls[0]).toEqual([]);
  });

  it('should not submit when form is invalid', () => {
    const fixture = TestBed.createComponent(BallastForm);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.patchValue({ lesserValue: 5, upperValue: 10 });
    fixture.detectChanges();

    component.submit();

    expect(mockDialogRef.close).not.toHaveBeenCalled();
  });
});
