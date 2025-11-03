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
  accessService = inject(AccessService);
  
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
        error: (error: HttpErrorResponse) => {
          if (error.status >= 400 && error.status < 500) {
            var apiError: ErrorResponse = error.error;
            this.errorMessage.set(`Ha ocurrido un error al registrar la salida de la atracción: ${apiError.message}`);
          } else {
            this.errorMessage.set("Ha ocurrido un error inesperado al registrar la salida de la atracción. Por favor, intente nuevamente más tarde.");
          } 
        }
      });
    } else {
      this.errorMessage.set("Por favor, seleccione una visita para registrar la salida.");
    }
  }
}
