import {Component, inject, signal, ViewChild} from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule, NgForm } from '@angular/forms';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { CommonModule } from '@angular/common';
import { EventService } from '../../services/event.service';
import { ErrorResponse } from '../../../../models/error.model';
import { HttpErrorResponse } from '@angular/common/http';
import { EventCreatedResponseDTO, EventCreationDTO } from '../../models/event.model';
import { ErrorMessageService } from '../../../../core/services/error-message.service';

@Component({
  selector: 'app-event-create-form',
  standalone: true,
  imports: [
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    FormsModule,
    MatDatepickerModule,
    CommonModule
  ],
  templateUrl: './event-create-form.component.html',
  styleUrls: ['./event-create-form.component.css']
})
export class EventCreateFormComponent {
  @ViewChild('eventForm') form!: NgForm;

  event: EventCreationDTO = {
    name: '',
    date: new Date(),
    time: '',
    capacity: 0,
    additionalCost: 0
  };

  successMessage = signal<string | null>(null);
  errorMessage= signal<string | null>(null);

  private eventService = inject(EventService);
  private errorMessageService = inject(ErrorMessageService);

  createEvent() {
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.eventService.createEvent(this.event).subscribe({
      next: (response: EventCreatedResponseDTO) => {
        console.log(response);

        this.event = {
          name: '',
          date: new Date(),
          time: '',
          capacity: 0,
          additionalCost: 0
        };

        setTimeout(() => {
          this.form.resetForm(this.event);
        }, 0);

        this.successMessage.set(`Evento creado exitosamente con ID: ${response.eventId}`);
      },
      error: (error: HttpErrorResponse) => {
        if (error.status >= 400 && error.status < 500) {
          this.errorMessage.set(this.errorMessageService.getGenericMessage(error.status));
        } else {
          this.errorMessage.set('Ha ocurrido un error en el servidor. Por favor, intente nuevamente más tarde.');
          console.error('An unexpected error occurred:', error);
        }
      }
    });
  }
}
