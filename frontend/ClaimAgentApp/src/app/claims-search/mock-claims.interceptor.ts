import { HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { delay, of } from 'rxjs';
import { ClaimDto } from './claims.service';

const claims: ClaimDto[] = [
  { id: '1', customerName: 'Alex Parker', status: 'Submitted', amount: 500 },
  { id: '2', customerName: 'Morgan Reed', status: 'Approved', amount: 1200 },
  { id: '3', customerName: 'Alex Rivera', status: 'Rejected', amount: 150000 }
];

export const mockClaimsInterceptor: HttpInterceptorFn = (request, next) => {
  if (request.method !== 'GET' || request.url !== '/api/claims/search') {
    return next(request);
  }

  const query = (request.params.get('q') ?? '').toLowerCase();
  const results = claims.filter(claim => claim.customerName.toLowerCase().includes(query));
  return of(new HttpResponse({ status: 200, body: results })).pipe(delay(250));
};
