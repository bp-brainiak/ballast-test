import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BallastRecord } from '../models/ballast-record';

export interface CreateBallastRequest {
  lesserValue: number;
  upperValue: number;
  emailAddress: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class BallastService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/ballast';

  getAll(): Observable<BallastRecord[]> {
    return this.http.get<BallastRecord[]>(this.apiUrl);
  }

  getById(id: number): Observable<BallastRecord> {
    return this.http.get<BallastRecord>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateBallastRequest): Observable<number> {
    return this.http.post<number>(this.apiUrl, request);
  }

  update(id: number, request: CreateBallastRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
