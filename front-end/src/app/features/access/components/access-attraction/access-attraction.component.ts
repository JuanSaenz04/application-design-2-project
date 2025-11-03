import { Component, inject, OnInit, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { AccessService } from '../../services/access.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorResponse } from '../../../../models/error.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AttractionService } from '../../../attractions/services/attraction.service';
import { Observable } from 'rxjs';
import { AttractionSummary } from '../../../attractions/models/attraction.model';
import { MatOptionModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-access-attraction',
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatOptionModule,
    MatSelectModule
  ],
  templateUrl: './access-attraction.component.html',
  styleUrl: './access-attraction.component.css'
})
export class AccessAttractionComponent implements OnInit{
    accessService = inject(AccessService);
    attractionService = inject(AttractionService);

    attractions$!: Observable<AttractionSummary[]>;
    attractionId = signal<string>('');
    ticketId = signal<string>('')
    errorMessage = signal<string | null>(null);
    successMessage = signal<string | null>(null);

    ngOnInit() {
        this.attractions$ = this.attractionService.getAttractions();
    }

    onSubmit() {
        this.accessService.enterAttraction(this.attractionId(), this.ticketId().trim()).subscribe({
            next: (response) => {
                this.successMessage.set(`Visita registrada con ID: ${response.visitId}`);
                this.errorMessage.set(null);
                this.attractionId.set('');
                this.ticketId.set('');
            },
            error: (error: HttpErrorResponse) => {
                this.successMessage.set(null);
                if (error.status >= 400 && error.status < 500) {
                    if (error.status === 400) {
                      this.errorMessage.set("Debes ingresar un ID de ticket válido.");
                    } else {
                      var apiError: ErrorResponse = error.error;
                      this.errorMessage.set(`Ha ocurrido un error al registrar la visita: ${apiError.message}`);
                    }
                } else {
                    this.errorMessage.set("Ha ocurrido un error inesperado al registrar la visita. Por favor, intente nuevamente más tarde.");
                }
            }
        });
    }

}
