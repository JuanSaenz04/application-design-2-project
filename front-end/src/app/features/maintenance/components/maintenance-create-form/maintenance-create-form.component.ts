import { Component, ViewChild, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';

import { MaintenanceCreatedResponseDTO, MaintenanceCreationDTO } from '../../models/maintenance.model';
import { ErrorResponse } from '../../../../models/error.model';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatSelectModule } from '@angular/material/select';
import { MaintenanceService } from '../../services/maintenance.service';
import { ActivatedRoute } from '@angular/router';


@Component({
    selector: 'app-maintenance-create-form',
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        MatCardModule,
        MatFormFieldModule,
        MatInputModule,
        MatButtonModule,
        MatSelectModule,      
        MatCheckboxModule
    ],
    templateUrl: './maintenance-create-form.component.html',
    styleUrls: ['./maintenance-create-form.component.css']
})
export class MaintenanceCreateFormComponent implements OnInit {
    maintenance: MaintenanceCreationDTO = {
        attractionId: '',
        description: '',
        scheduledStart: '',
        estimatedDuration: ''
    };
    
    errorMessage: string | null = null;
    successMessage: string | null = null;
    @ViewChild('maintenanceForm') form!: NgForm;

    constructor(private maintenanceService: MaintenanceService, private route: ActivatedRoute) { }

    ngOnInit(): void {
        const id = this.route.snapshot.paramMap.get('id');
        if (id) {
            this.maintenance.attractionId = id;
        }
    }
    
    createMaintenance() {
        this.errorMessage = null;
        this.maintenanceService.createMaintenance(this.maintenance).subscribe({
            next: (response) => {
                const created = response as unknown as MaintenanceCreatedResponseDTO;
                console.log('Attraction created:', created);
                    this.successMessage = 'Mantenimiento creado con ID: ' + created.maintenanceId;
                    this.maintenance = {
                        attractionId: '',
                        description: '',
                        scheduledStart: '',
                        estimatedDuration: ''
                    };
                    setTimeout(() => {
                        this.form.resetForm();
                    }, 0);
            },
            error: (error: HttpErrorResponse) => {
                if (error.status >= 400 && error.status < 500) {
                    const errorResponse: ErrorResponse = error.error;
                    this.errorMessage = errorResponse?.message ?? 'Pedido invalido.';
                } else {
                    this.errorMessage = 'Ocurrió un error inesperado. Por favor, inténtelo de nuevo.';
                }
                console.error('Create attraction error:', error);
            }
        });
    }
}
