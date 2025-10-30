import { Component, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';

import { AttractionCreationDTO, AttractionCreatedResponseDTO } from '../../models/attraction.model';
import { ErrorResponse } from '../../../../models/error.model';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatSelectModule } from '@angular/material/select';
import { AttractionService } from '../../services/attraction.service';


@Component({
    selector: 'app-attraction-create-form',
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
    templateUrl: './attraction-create-form.component.html',
    styleUrls: ['./attraction-create-form.component.css']
})
export class AttractionCreateFormComponent {
    attraction: AttractionCreationDTO = {
        name: '',
        capacity: 0,
        type: '',
        minimumAge: 0,
        isActive: true
    };

    errorMessage: string | null = null;
    successMessage: string | null = null;
    @ViewChild('attractionForm') form!: NgForm;

    constructor(private attractionService: AttractionService) { }

    createAttraction() {
        this.errorMessage = null;
        this.attractionService.addAttraction(this.attraction).subscribe({
            next: (response) => {
                const created = response as unknown as AttractionCreatedResponseDTO;
                console.log('Attraction created:', created);
                    this.successMessage = 'Atraccion creada con ID: ' + created.attractionId;
                    this.attraction = {
                        name: '',
                        capacity: 0,
                        type: '',
                        minimumAge: 0,
                        isActive: true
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