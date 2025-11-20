import { Component, inject, ViewChild } from '@angular/core';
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
import { ErrorMessageService } from '../../../../core/services/error-message.service';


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

    constructor() { }

    private attractionService = inject(AttractionService);
    private errorMessageService = inject(ErrorMessageService);

    createAttraction() {
        this.errorMessage = null;
        this.attractionService.addAttraction(this.attraction).subscribe({
            next: (response) => {
                const created = response as unknown as AttractionCreatedResponseDTO;
                console.log('Attraction created:', created);
                    this.errorMessage = null;
                    this.successMessage = 'Atraccion creada con ID: ' + created.attractionId;
                    this.form.resetForm({
                        name: '',
                        capacity: 0,
                        type: '',
                        minimumAge: 0,
                        isActive: true
                    });
            },
            error: (error: HttpErrorResponse) => {
                this.successMessage = null;
                if (error.status >= 400 && error.status < 500) {
                    switch (error.status) {
                        case 409:
                            this.errorMessage = this.errorMessageService.getMessage('ATTRACTION_NAME_DUPLICATE');
                            return;
                        default:
                            this.errorMessage = this.errorMessageService.getGenericMessage(error.status);
                    }
                } else {
                    this.errorMessage = 'Ocurrió un error inesperado. Por favor, inténtelo de nuevo.';
                }
                console.error('Create attraction error:', error);
            }
        });
    }
}
