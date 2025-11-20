import { Component, OnInit } from '@angular/core';
import { map, Observable } from 'rxjs';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AttractionSummary } from '../../models/attraction.model';
import { AttractionService } from '../../services/attraction.service';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { ErrorResponse } from '../../../../models/error.model';
import { HttpErrorResponse } from '@angular/common/http';
import { HasRoleDirective } from '../../../auth/directives/has-role.directive';
@Component({
  selector: 'app-attractions-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatListModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatIconModule,
    MatButtonModule,
    HasRoleDirective
  ],
  templateUrl: './attractions-list.component.html',
  styleUrls: ['./attractions-list.component.css']
})
export class AttractionsListComponent implements OnInit {
  attractions$!: Observable<AttractionSummary[]>;
  errorMessage: string = '';

  constructor(private attractionService: AttractionService) { }

  ngOnInit(): void {
    this.attractions$ = this.attractionService.getAttractions();
  }
  viewAttraction(attractionId: number) {
    console.log(`Ver detalle de la atracción ${attractionId}`);
  }

  deleteAttraction(attractionId: string) {
    this.attractionService.deleteAttraction(attractionId).subscribe({
      next: () => {
        this.attractions$ = this.attractions$.pipe(
          map(attractions => attractions.filter(a => a.attractionId !== attractionId))
        );
      },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage = errorResponse.message;
        console.error(error);
      }
    });
  }
}
