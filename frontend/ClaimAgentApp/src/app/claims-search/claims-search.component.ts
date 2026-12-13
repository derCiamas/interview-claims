import { Component, OnInit } from '@angular/core';
import { ReactiveFormsModule, FormControl } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { ClaimDto, ClaimsService } from './claims.service';

@Component({
  selector: 'app-claims-search',
  standalone: true,
  imports: [ReactiveFormsModule, NgFor, NgIf],
  template: `
    <h1>Claims</h1>
    <label for="search">Search by client</label>
    <input id="search" [formControl]="term">
    <div *ngIf="loading">Loading...</div>
    <ul>
      <li *ngFor="let claim of results">{{ claim.customerName }} - {{ claim.status }}</li>
    </ul>
  `
})
export class ClaimsSearchComponent implements OnInit {
  readonly term = new FormControl('');
  results: ClaimDto[] = [];
  loading = false;

  constructor(private searchService: ClaimsService) {}

  ngOnInit(): void {
    this.loading = true;
    this.searchService.search(this.term.valueChanges)
      .subscribe(results => {
        this.loading = false;
        this.results = results;
      });
  }
}
