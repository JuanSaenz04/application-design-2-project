import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { IncidentService } from '../../services/incident.service';
import { HttpErrorResponse } from '@angular/common/http';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {ErrorResponse} from '../../../../models/error.model';
import { IncidentSummaryDTO } from '../../models/incident.model';

@Component({
  selector: 'app-incident-list',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule,
    MatCardHeader,
    MatCardTitle,
    MatCardContent,
    MatCard
  ],
  templateUrl: './incident-list.component.html',
  styleUrls: ['./incident-list.component.css']
})
export class IncidentListComponent implements OnInit {

  incidents: IncidentSummaryDTO[] = [];
  displayedColumns: string[] = ['id', 'reason', 'actions'];

  errorMessage: string | null = null;
  isLoading = false;

  constructor(private incidentService: IncidentService) {}

  ngOnInit() {
    this.loadIncidents();
  }

  loadIncidents() {
    this.isLoading = true;
    this.errorMessage = null;

    this.incidentService.getIncidents().subscribe({
      next: (data: IncidentSummaryDTO[]) => {
        this.incidents = data;
        this.isLoading = false;
      },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage = errorResponse.message;
        console.error(error);
        this.isLoading = false;
      }
    });
  }

  viewIncident(incidentId: string) {
    console.log(`Ver detalle del incidente ${incidentId}`);
  }

  deleteIncident(incidentId: string) {
    console.log(`Eliminar incidente ${incidentId}`);
  }
}
