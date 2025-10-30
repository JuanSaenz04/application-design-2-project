import { Component, OnInit, Input } from '@angular/core';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { IncidentSummaryDTO } from '../../models/incident.model';
import { IncidentService } from '../../services/incident.service';
import { AttractionService } from '../../../attractions/services/attraction.service';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-incident-list',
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
  templateUrl: './incident-list.component.html',
  styleUrl: './incident-list.component.css'
})
export class IncidentListComponent implements OnInit {
  @Input() attractionId?: string;
  incidents$!: Observable<IncidentSummaryDTO[]>;

  constructor(
    private incidentService: IncidentService,
    private attractionService: AttractionService,
  ) { }

  ngOnInit(): void {
    if (this.attractionId) {
      this.incidents$ = this.attractionService.getIncidentsOfAttraction(this.attractionId);
    } else {
      this.incidents$ = this.incidentService.getIncidents();
    }
  }
}
