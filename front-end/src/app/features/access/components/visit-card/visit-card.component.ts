import { Component, input, Input } from '@angular/core';
import { VisitDTO } from '../../models/access.model';
import { MatCardModule } from '@angular/material/card';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-visit-card',
  imports: [MatCardModule, CommonModule],
  templateUrl: './visit-card.component.html',
  styleUrl: './visit-card.component.css'
})
export class VisitCardComponent {
  visit = input<VisitDTO>();
  selected = input<boolean>(false);
}
