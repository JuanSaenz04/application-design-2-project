import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { TimeService } from '../../services/time.service';
import { GetTimeDTO, SetTimeRequest } from '../../models/time.model';
import { Observable, tap } from 'rxjs';

@Component({
  selector: 'app-set-time',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './set-time.component.html',
  styleUrl: './set-time.component.css'
})
export class SetTimeComponent implements OnInit {
  timeValue: string = '';
  currentTime$!: Observable<GetTimeDTO>;
  timeService = inject(TimeService);
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.loadCurrentTime();
  }

  loadCurrentTime(): void {
    this.currentTime$ = this.timeService.getTime().pipe(
      tap(data => {
        this.timeValue = data.timeValue.substring(0, 16);
      })
    );
  }

  setTime(): void {
    if (this.timeValue) {
      const request: SetTimeRequest = {
        timeValue: this.timeValue
      };
      this.timeService.setTime(request).subscribe({
        next: () => {
          this.successMessage.set('Se ha establecido la hora correctamente.');
          this.errorMessage.set(null);
          this.loadCurrentTime();
        },
        error: (err) => {
          this.errorMessage.set('Error al establecer la hora: ' + err.message);
          this.successMessage.set(null);
        }
      });
    }
  }
}
