import { Component } from '@angular/core';
import { ClaimsSearchComponent } from './claims-search/claims-search.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [ClaimsSearchComponent],
  template: '<app-claims-search></app-claims-search>'
})
export class AppComponent {}
