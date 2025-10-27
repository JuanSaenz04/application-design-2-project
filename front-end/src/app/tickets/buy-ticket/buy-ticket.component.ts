import { Component } from '@angular/core';
import { TicketCreationDTO } from '../../models/Ticket';
import { TicketService } from '../../core/TicketService';
import { CommonModule } from '@angular/common';
import { take } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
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
  constructor(private ticketService: TicketService) { }

  ticket: TicketCreationDTO = {
    visitDate: new Date()
  }

  onTicketCreate() {
    this.ticketService.buyTicket(this.ticket).pipe(take(1)).subscribe(response => {
      console.log('Ticket created with ID:', response.ticketId);
    });
  }
}
