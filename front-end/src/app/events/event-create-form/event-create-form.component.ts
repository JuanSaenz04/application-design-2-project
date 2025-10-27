import { Component } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule } from '@angular/forms';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { CommonModule } from '@angular/common';
import { EventService } from '../../core/EventService';
import { EventCreationDTO, EventCreatedResponseDTO } from '../../models/Event';
import { ErrorResponse } from '../../models/Error';
import { HttpErrorResponse } from '@angular/common/http';
import { EventService } from '../../core/EventService';
import { ErrorResponse } from '../../models/Error';
import { EventCreatedResponseDTO, EventCreationDTO } from '../../models/Event';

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
  event: EventCreationDTO = {
    name: '',
    date: new Date(),
    time: '',
    capacity: 0,
    additionalCost: 0
  };

  errorMessage: string | null = null;

  constructor(private eventService: EventService) {}

  createEvent() {
    this.errorMessage = null;

    this.eventService.createEvent(this.event).subscribe({
      next: (response: EventCreatedResponseDTO) => {
        console.log(response);
      },
      error: (error: HttpErrorResponse) => {
        if (error.status >= 400 && error.status < 500) {
          const errorResponse: ErrorResponse = error.error;
          this.errorMessage = errorResponse.message;
        } else {
          this.errorMessage = 'An unexpected error occurred. Please try again.';
        }
        console.error('An unexpected error occurred:', error);
      }
    });
  }
}
