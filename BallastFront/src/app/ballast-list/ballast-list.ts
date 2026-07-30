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
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { DatePipe } from '@angular/common';
import { BallastService, CreateBallastRequest } from '../services/ballast.service';
import { BallastRecord } from '../models/ballast-record';
import { BallastForm } from '../ballast-form/ballast-form';

@Component({
  selector: 'app-ballast-list',
  imports: [
    MatTableModule,
    MatProgressSpinnerModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    DatePipe,
  ],
  templateUrl: './ballast-list.html',
  styleUrl: './ballast-list.css',
})
export class BallastList {
  private readonly ballastService = inject(BallastService);
  private readonly dialog = inject(MatDialog);

  protected readonly records = signal<BallastRecord[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly displayedColumns = signal([
    'id',
    'lesserValue',
    'upperValue',
    'emailAddress',
    'recordedAt',
    'actions',
  ]);

  protected readonly hasData = computed(() => this.records().length > 0);

  constructor() {
    this.loadRecords();
  }

  private loadRecords(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.ballastService.getAll().subscribe({
      next: (data) => {
        this.records.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(
          err?.message ?? 'Failed to load ballast records.'
        );
        this.isLoading.set(false);
      },
    });
  }

  protected refresh(): void {
    this.loadRecords();
  }

  protected openCreate(): void {
    const dialogRef = this.dialog.open(BallastForm, {
      width: '400px',
      data: {},
    });

    dialogRef.afterClosed().subscribe((result?: CreateBallastRequest) => {
      if (!result) return;
      this.ballastService.create(result).subscribe({
        next: () => this.loadRecords(),
        error: (err) => this.errorMessage.set(err?.message ?? 'Failed to create record.'),
      });
    });
  }

  protected openEdit(record: BallastRecord): void {
    const dialogRef = this.dialog.open(BallastForm, {
      width: '400px',
      data: { record },
    });

    dialogRef.afterClosed().subscribe((result?: CreateBallastRequest) => {
      if (!result) return;
      this.ballastService.update(record.id, result).subscribe({
        next: () => this.loadRecords(),
        error: (err) => this.errorMessage.set(err?.message ?? 'Failed to update record.'),
      });
    });
  }

  protected deleteRecord(record: BallastRecord): void {
    if (!confirm(`Are you sure you want to delete record ${record.id}?`)) {
      return;
    }

    this.ballastService.delete(record.id).subscribe({
      next: () => this.loadRecords(),
      error: (err) => this.errorMessage.set(err?.message ?? 'Failed to delete record.'),
    });
  }
}
