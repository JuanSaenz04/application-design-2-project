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
import { ErrorKey, ErrorMessageService } from '../../../../core/services/error-message.service';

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
    private accessService = inject(AccessService);
    private attractionService = inject(AttractionService);
    private errorMessageService = inject(ErrorMessageService);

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
                this.successMessage.set(`¡Éxito! Visita registrada con ID: ${response.visitId}`);
                this.errorMessage.set(null);
                this.attractionId.set('');
                this.ticketId.set('');
            },
            error: (error: HttpErrorResponse) => {
                this.successMessage.set(null);
                switch (error.status) {
                  case 403:
                    const errorResponse = error.error as ErrorResponse;
                    let errorKey: ErrorKey;
                    switch (errorResponse.message) {
                      case "No valid QR tickets found for NFC access":
                        errorKey = 'ACCESS_NO_VALID_QR_TICKET';
                        break;
                      case "Attraction at full capacity":
                        errorKey = 'ATTRACTION_CAPACITY_FULL';
                        break;
                      case "The attraction is not accepting entries.":
                        errorKey = 'ATTRACTION_NOT_ACCEPTING_VISITORS';
                        break;
                      case "Ticket not valid for today":
                        errorKey = 'INVALID_TICKET_DATE';
                        break;
                      case "Minimum age not met":
                        errorKey = 'MINIMUM_AGE_NOT_MET';
                        break;
                      case "The ticket does not provide access to this attraction":
                        errorKey = 'INVALID_TICKET_FOR_ATTRACTION';
                        break;
                      case "Ticket is already in use":
                        errorKey = 'TICKET_ALREADY_USED';
                        break;
                      default:
                        errorKey = 'ATTRACTION_ACCESS_DENIED';
                        return;
                    }
                    this.errorMessage.set(this.errorMessageService.getMessage(errorKey));
                    break;
                  default:
                      this.errorMessage.set(this.errorMessageService.getGenericMessage(error.status));
                      break;
                  }
            }
        });
    }

}
