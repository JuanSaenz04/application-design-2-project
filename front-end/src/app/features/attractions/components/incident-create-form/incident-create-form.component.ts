import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { ActivatedRoute } from '@angular/router';
import { RouterModule } from '@angular/router';

import { IncidentCreationDTO, IncidentCreationResponseDTO } from '../../models/incident.model';
import { ErrorResponse } from '../../../../models/error.model';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatSelectModule } from '@angular/material/select';
import { AttractionService } from '../../services/attraction.service';
import { MatIconModule } from '@angular/material/icon';


@Component({
    selector: 'app-incident-create-form',
    standalone: true,
    imports: [
        CommonModule,
        RouterModule,
        FormsModule,
        MatCardModule,
        MatFormFieldModule,
        MatInputModule,
        MatButtonModule,
        MatIconModule,
        MatSelectModule,      
        MatCheckboxModule
    ],
    templateUrl: './incident-create-form.component.html',
    styleUrls: ['./incident-create-form.component.css']
})
export class IncidentCreateFormComponent implements OnInit {
    incident: IncidentCreationDTO = {
        reason: '',
        attractionId: '',
        isActive: true
    };

    errorMessage: string | null = null;
    successMessage: string | null = null;
    @ViewChild('incidentForm') form!: NgForm;

    constructor(private attractionService: AttractionService, private route: ActivatedRoute) { }

    ngOnInit(): void {
        const idFromRoute = this.route.snapshot.paramMap.get('id') ?? '';
        this.incident.attractionId = idFromRoute;
    }

    createIncident() {
        this.errorMessage = null;
        this.attractionService.addIncidentToAttraction(this.incident).subscribe({
            next: (response) => {
                const created = response as unknown as IncidentCreationResponseDTO;
                console.log('Incidente creado:', created);
                if (this.form) {
                    this.form.resetForm({
                        reason: '',
                        attractionId: this.incident.attractionId,
                        isActive: true
                    });
                }
                this.successMessage = 'Incidente creado con éxito.';
            },
            error: (error: HttpErrorResponse) => {
                if (error.status >= 400 && error.status < 500) {
                    const errorResponse: ErrorResponse = error.error;
                    this.errorMessage = errorResponse?.message ?? 'Invalid request.';
                } else {
                    this.errorMessage = 'An unexpected error occurred. Please try again.';
                }
                console.error('Create incident error:', error);
            }
        });
    }
}
