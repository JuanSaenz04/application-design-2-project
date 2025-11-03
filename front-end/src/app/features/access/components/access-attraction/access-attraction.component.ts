import { Component, inject, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { AccessService } from '../../services/access.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorResponse } from '../../../../models/error.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-access-attraction',
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './access-attraction.component.html',
  styleUrl: './access-attraction.component.css'
})
export class AccessAttractionComponent {
    accessService = inject(AccessService);

    attractionId = signal<string>('');
    ticketId = signal<string>('')
    errorMessage = signal<string | null>(null);
    successMessage = signal<string | null>(null);

    onSubmit() {
        this.accessService.enterAttraction(this.attractionId(), this.ticketId()).subscribe({
            next: (response) => {
                this.successMessage.set(`Visita registrada con ID: ${response.visitId}`);
                this.errorMessage.set(null);
                this.attractionId.set('');
                this.ticketId.set('');
            },
            error: (error: HttpErrorResponse) => {
                this.successMessage.set(null);
                if (error.status >= 400 && error.status < 500) {
                    var apiError: ErrorResponse = error.error;
                    this.errorMessage.set(`Ha ocurrido un error al registrar la visita: ${apiError.message}`);
                } else {
                    this.errorMessage.set("Ha ocurrido un error inesperado al registrar la visita. Por favor, intente nuevamente más tarde.");
                }
            }
        });
    }

}
