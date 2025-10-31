import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { AccessService } from '../../services/access.service';
import { AttractionReportDTO } from '../../models/report.model';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-attractions-report',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatListModule,
    MatIconModule,
    MatDividerModule,
  ],
  templateUrl: './attractions-report.component.html',
  styleUrl: './attractions-report.component.css'
})
export class AttractionsReportComponent {
  reports$?: Observable<AttractionReportDTO[]>;
  startDate: string = '';
  endDate: string = '';

  constructor(private accessService: AccessService) {}

  generate() {
    if (!this.startDate || !this.endDate) return;
    this.reports$ = this.accessService.getAttractionsVisitsBetweenDates(this.startDate, this.endDate);
  }
}
