import { Component, inject, OnInit, signal } from '@angular/core';
import { AccessService } from '../../services/access.service';
import { Observable } from 'rxjs';
import { VisitDTO } from '../../models/access.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { VisitCardComponent } from '../visit-card/visit-card.component';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorResponse } from '../../../../models/error.model';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { ErrorMessageService } from '../../../../core/services/error-message.service';

@Component({
  selector: 'app-exit-attraction',
  imports: [
    CommonModule,
    FormsModule,
    VisitCardComponent,
    MatCardModule,
    MatButtonModule
  ],
  standalone: true,
  templateUrl: './exit-attraction.component.html',
  styleUrls: ['./exit-attraction.component.css']
})
export class ExitAttractionComponent implements OnInit {
  private accessService = inject(AccessService);
  private errorMessageService = inject(ErrorMessageService);
  
  visits$!: Observable<VisitDTO[]>;
  selectedVisitId = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.visits$ = this.accessService.getUnexitedVisits();
  }

  handleExit() {
    if (this.selectedVisitId()) {
      this.accessService.exitAttraction(this.selectedVisitId()!).subscribe({
        next: () => {
          this.visits$ = this.accessService.getUnexitedVisits();
          this.selectedVisitId.set(null);
          this.errorMessage.set(null);
        },
        error: (err: HttpErrorResponse) => {
          this.errorMessage.set(this.errorMessageService.getGenericMessage(err.status));
        }
      });
    } else {
      this.errorMessage.set("Por favor, seleccione una visita para registrar la salida.");
    }
  }
}
