import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AttractionSummary } from '../../models/attraction.model';
import { AttractionService } from '../../services/attraction.service';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-attraction-summary',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatListModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatIconModule,
    MatButtonModule,
  ],
  templateUrl: './attraction-summary.component.html',
  styleUrl: './attraction-summary.component.css'
})
export class AttractionSummaryComponent implements OnInit {
  attractions$!: Observable<AttractionSummary[]>;

  constructor(private attractionService: AttractionService) { }

  ngOnInit(): void {
    this.attractions$ = this.attractionService.getAttractions();
  }
}
