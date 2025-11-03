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
import { ActivatedRoute, RouterModule } from '@angular/router';
import { MatDatepickerApply, MatDatepickerModule } from '@angular/material/datepicker';
import { MatIconModule } from '@angular/material/icon';


@Component({
    selector: 'app-maintenance-create-form',
    standalone: true,
    imports: [
        CommonModule,
        RouterModule,
        FormsModule,
        MatCardModule,
        MatFormFieldModule,
        MatInputModule,
        MatButtonModule,
        MatSelectModule,
        MatDatepickerModule,
        MatCheckboxModule,
        MatIconModule
    ],
    templateUrl: './maintenance-create-form.component.html',
    styleUrls: ['./maintenance-create-form.component.css']
})
export class MaintenanceCreateFormComponent implements OnInit {
    maintenance: MaintenanceCreationDTO = {
        attractionId: '',
        description: '',
        scheduledStart: '', //  el ISO string final
        estimatedDuration: '' // formato "HH:mm:ss"
    };

    scheduledStartDate: Date | null = null;
    scheduledStartTime: string = ''; // formato "HH:mm"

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
        if (this.scheduledStartDate && this.scheduledStartTime) {
            const [hours, minutes] = this.scheduledStartTime.split(':').map(Number);
            const combined = new Date(this.scheduledStartDate);
            combined.setHours(hours, minutes, 0, 0);

            // construir string con offset local (ej: "2025-10-31T15:01:00-03:00")
            const offset = -combined.getTimezoneOffset(); // offset en minutos (ej: 180 para UTC-3)
            const sign = offset >= 0 ? '+' : '-';
            const absOffset = Math.abs(offset);
            const offsetHours = String(Math.floor(absOffset / 60)).padStart(2, '0');
            const offsetMinutes = String(absOffset % 60).padStart(2, '0');

            const year = combined.getFullYear();
            const month = String(combined.getMonth() + 1).padStart(2, '0');
            const day = String(combined.getDate()).padStart(2, '0');
            const hour = String(combined.getHours()).padStart(2, '0');
            const minute = String(combined.getMinutes()).padStart(2, '0');
            const second = String(combined.getSeconds()).padStart(2, '0');

            this.maintenance.scheduledStart = `${year}-${month}-${day}T${hour}:${minute}:${second}${sign}${offsetHours}:${offsetMinutes}`;
        }
        this.maintenanceService.createMaintenance(this.maintenance).subscribe({
            next: (response) => {
                const created = response as unknown as MaintenanceCreatedResponseDTO;
                console.log('Attraction created:', created);
                this.successMessage = 'Mantenimiento creado con ID: ' + created.maintenanceId;
                if (this.form) {
                    this.form.resetForm({
                        attractionId: this.maintenance.attractionId,
                        description: '',
                        scheduledStartDate: null,
                        scheduledStartTime: '',
                        estimatedDuration: ''
                    });
                }
                this.scheduledStartDate = null;
                this.scheduledStartTime = '';
                this.maintenance.scheduledStart = '';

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
