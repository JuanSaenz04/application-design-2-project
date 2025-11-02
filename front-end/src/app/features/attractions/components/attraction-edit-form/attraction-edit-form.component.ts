import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatSelectModule } from '@angular/material/select';
import { AttractionCreationDTO, AttractionDetailDTO } from '../../models/attraction.model';
import { ErrorResponse } from '../../../../models/error.model';
import { AttractionService } from '../../services/attraction.service';

@Component({
  selector: 'app-attraction-edit-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatCheckboxModule,
  ],
  templateUrl: './attraction-edit-form.component.html',
  styleUrls: ['./attraction-edit-form.component.css']
})
export class AttractionEditFormComponent implements OnInit {
  attractionId!: string;

  model: AttractionCreationDTO = {
    name: '',
    capacity: 0,
    type: '',
    minimumAge: 0,
    isActive: true,
  };

  loading = true;
  errorMessage: string | null = null;
  successMessage: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private attractionService: AttractionService,
  ) {}

  ngOnInit(): void {
    this.attractionId = this.route.snapshot.paramMap.get('id')!;
    this.attractionService.getAttractionById(this.attractionId).subscribe({
      next: (detail: AttractionDetailDTO) => {
        this.model = {
          name: detail.name,
          capacity: detail.capacity,
          type: detail.type,
          minimumAge: detail.minimumAge,
          isActive: detail.isActive,
        };
        this.loading = false;
      },
      error: (error: HttpErrorResponse) => {
        this.loading = false;
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage = errorResponse?.message ?? 'No se pudo cargar la atracción.';
        console.error(error);
      }
    });
  }

  updateAttraction() {
    this.errorMessage = null;
    this.successMessage = null;
    this.attractionService.updateAttraction(this.attractionId, this.model).subscribe({
      next: () => {
        this.successMessage = 'Atracción actualizada correctamente';
      },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage = errorResponse?.message ?? 'No se pudo actualizar la atracción.';
        console.error(error);
      }
    });
  }
}

