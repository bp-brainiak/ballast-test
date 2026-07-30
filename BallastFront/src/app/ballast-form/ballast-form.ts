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

import { Component, computed, inject, signal } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import { MatDialogModule, MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { BallastRecord } from '../models/ballast-record';

export interface BallastFormData {
  record?: BallastRecord;
}

function lesserThanOrEqualToZero(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value as number | null | undefined;
    if (value === null || value === undefined) return null;
    return value <= 0 ? null : { lesserThanOrEqualToZero: true };
  };
}

function greaterThanOrEqualToZero(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value as number | null | undefined;
    if (value === null || value === undefined) return null;
    return value >= 0 ? null : { greaterThanOrEqualToZero: true };
  };
}

@Component({
  selector: 'app-ballast-form',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
  ],
  templateUrl: './ballast-form.html',
  styleUrl: './ballast-form.css',
})
export class BallastForm {
  private readonly dialogRef = inject(MatDialogRef<BallastForm>);
  private readonly data = inject<BallastFormData>(MAT_DIALOG_DATA);
  private readonly fb = inject(FormBuilder);

  protected readonly isEdit = signal(!!this.data.record);
  protected readonly dialogTitle = computed(() =>
    this.isEdit() ? 'Edit Ballast Record' : 'Create Ballast Record'
  );

  readonly form = this.fb.group({
    lesserValue: this.fb.nonNullable.control(
      this.data.record?.lesserValue ?? 0,
      [Validators.required, lesserThanOrEqualToZero()]
    ),
    upperValue: this.fb.nonNullable.control(
      this.data.record?.upperValue ?? 0,
      [Validators.required, greaterThanOrEqualToZero()]
    ),
    emailAddress: this.fb.nonNullable.control(
      this.data.record?.emailAddress ?? ''
    ),
  });

  protected submit(): void {
    if (this.form.invalid) return;

    const value = this.form.getRawValue();
    this.dialogRef.close({
      lesserValue: value.lesserValue,
      upperValue: value.upperValue,
      emailAddress: value.emailAddress || null,
    });
  }

  protected cancel(): void {
    this.dialogRef.close();
  }
}
