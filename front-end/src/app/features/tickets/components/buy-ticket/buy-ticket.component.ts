import { Component } from '@angular/core';
import { TicketCreationDTO } from '../../models/ticket.model';
import { TicketService } from '../../services/ticket.service';
import { EventService } from '../../../events/services/event.service';
import { CommonModule } from '@angular/common';
import { take } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import {MatCheckboxChange, MatCheckboxModule} from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';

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
  constructor(private ticketService: TicketService, private eventService: EventService) { }

  ticket: TicketCreationDTO = {
    visitDate: new Date(),
    eventId: ''
  }

  availableEvents: { eventId: string, name: string }[] = [];

  ngOnInit(): void {
    this.eventService.getEvents().pipe(take(1)).subscribe({
      next: (events) => {
        this.availableEvents = [{ eventId: '', name: '' }, ...events];
      },
      error: (err) => console.error('Error cargando los eventos:', err)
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
    this.ticketService.buyTicket(this.ticket).pipe(take(1)).subscribe(response => {
      console.log('Ticket creado con ID:', response.ticketId);
    });
  }
}
