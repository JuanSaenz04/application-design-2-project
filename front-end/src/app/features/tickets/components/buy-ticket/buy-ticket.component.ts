import {Component, signal, ViewChild} from '@angular/core';
import { TicketCreationDTO } from '../../models/ticket.model';
import { TicketService } from '../../services/ticket.service';
import { EventService } from '../../../events/services/event.service';
import { CommonModule } from '@angular/common';
import { take } from 'rxjs';
import {FormsModule, NgForm} from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import {TicketCreatedResponseDTO} from '../../models/ticket.model';
import {HttpErrorResponse} from '@angular/common/http';
import {ErrorResponse} from '../../../../models/error.model';
import {MatCheckboxModule} from '@angular/material/checkbox';

@Component({
  selector: 'app-buy-ticket',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule,
    MatCheckboxModule,
    MatButtonModule
  ],
  templateUrl: './buy-ticket.component.html',
  styleUrl: './buy-ticket.component.css'
})
export class BuyTicketComponent {
  @ViewChild('ticketForm') form!: NgForm;

  ticket: TicketCreationDTO = {
    visitDate: new Date(),
    eventId: ''
  }

  successMessage = signal<string | null>(null);
  errorMessage= signal<string | null>(null);
  availableEvents: { eventId: string, name: string }[] = [];
  constructor(private ticketService: TicketService, private eventService: EventService) { }

  ngOnInit(): void {
    this.eventService.getEvents().pipe(take(1)).subscribe({
      next: (events) => {
        this.availableEvents = [{ eventId: '', name: '' }, ...events];
      },
      error: (error) => {
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage.set(errorResponse.message);
      }
    });
  }

  onEventChange(event: any) {
    const selectedEventId = event.value;

    if (!selectedEventId) {
      this.ticket.eventId = '';
      return;
    }
    this.ticket.eventId = selectedEventId;
  }

  onTicketCreate() {
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.ticketService.buyTicket(this.ticket).subscribe({
      next: (response: TicketCreatedResponseDTO) => {
        console.log(response);

        this.ticket = {
          visitDate: new Date()
        };

        setTimeout(() => {
          this.form.resetForm(this.ticket);
        }, 0);

        this.successMessage.set(`Ticket comprado exitosamente con ID: ${response.ticketId}`);
      },
      error: (error: HttpErrorResponse) => {
        if (error.status >= 400 && error.status < 500) {
          const errorResponse: ErrorResponse = error.error;
          this.errorMessage.set(errorResponse.message);
        } else {
          this.errorMessage.set('An unexpected error occurred. Please try again.');
        }
        console.error('An unexpected error occurred:', error);
      }
    });
  }
}
