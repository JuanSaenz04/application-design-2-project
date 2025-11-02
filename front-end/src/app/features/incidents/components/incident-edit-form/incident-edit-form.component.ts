import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';

import { IncidentDetailDTO } from '../../models/incident.model';
import { ErrorResponse } from '../../../../models/error.model';
import { IncidentService } from '../../services/incident.service';

@Component({
  selector: 'app-incident-edit-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCheckboxModule,
    MatIconModule,
  ],
  templateUrl: './incident-edit-form.component.html',
  styleUrls: ['./incident-edit-form.component.css']
})
export class IncidentEditFormComponent implements OnInit {
  incidentId!: string;

  model: IncidentDetailDTO = {
    incidentId: '',
    reason: '',
    isActive: false,
    activeFrom: undefined,
    activeUntil: undefined,
  };

  loading = true;
  errorMessage: string | null = null;
  successMessage: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private incidentService: IncidentService,
  ) {}

  ngOnInit(): void {
    this.incidentId = this.route.snapshot.paramMap.get('id')!;
    this.incidentService.getIncidentById(this.incidentId).subscribe({
      next: (detail: IncidentDetailDTO) => {
        this.model = { ...detail };
        this.loading = false;
      },
      error: (error: HttpErrorResponse) => {
        this.loading = false;
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage = errorResponse?.message ?? 'No se pudo cargar la incidencia.';
        console.error(error);
      }
    });
  }

  get isScheduleBased(): boolean {
    return !!this.model.activeFrom || !!this.model.activeUntil;
  }

  updateIncident() {
    this.errorMessage = null;
    this.successMessage = null;

    // Si es por fechas (mantenimiento) no se modifica el IsActive directamente
    const payload: IncidentDetailDTO = {
      incidentId: this.model.incidentId,
      reason: this.model.reason,
      isActive: this.model.isActive,
      activeFrom: this.model.activeFrom,
      activeUntil: this.model.activeUntil,
    };

    this.incidentService.updateIncident(this.incidentId, payload).subscribe({
      next: () => {
        this.successMessage = 'Incidencia actualizada correctamente';
      },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage = errorResponse?.message ?? 'No se pudo actualizar la incidencia.';
        console.error(error);
      }
    });
  }
}

