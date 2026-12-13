import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { debounceTime, mergeMap, Observable } from 'rxjs';

export interface ClaimDto {
  id: string;
  customerName: string;
  status: string;
  amount: number;
}

@Injectable({ providedIn: 'root' })
export class ClaimsService {
  constructor(private http: HttpClient) {}

  search(term$: Observable<string | null>): Observable<ClaimDto[]> {
    return term$.pipe(
      debounceTime(300),
      mergeMap(term => this.http.get<ClaimDto[]>(
        '/api/claims/search',
        { params: { q: term ?? '' } }))
    );
  }
}
