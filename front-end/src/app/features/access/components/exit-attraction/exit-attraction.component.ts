import { Component, inject, OnInit, signal } from '@angular/core';
import { AccessService } from '../../services/access.service';
import { Observable } from 'rxjs';
import { VisitDTO } from '../../models/access.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { VisitCardComponent } from '../visit-card/visit-card.component';

@Component({
  selector: 'app-exit-attraction',
  imports: [
    CommonModule,
    FormsModule,
    VisitCardComponent
  ],
  standalone: true,
  templateUrl: './exit-attraction.component.html',
  styleUrls: ['./exit-attraction.component.css']
})
export class ExitAttractionComponent implements OnInit {
  accessService = inject(AccessService);
  
  visits$!: Observable<VisitDTO[]>;
  selectedVisitId = signal<string | null>(null);

  ngOnInit(): void {
    this.visits$ = this.accessService.getUnexitedVisits();
  }
}
