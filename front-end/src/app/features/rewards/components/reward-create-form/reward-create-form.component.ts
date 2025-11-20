import {Component, signal, ViewChild} from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import {FormsModule, NgForm} from '@angular/forms';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { CommonModule } from '@angular/common';
import { RewardService } from '../../services/reward.service';
import { RewardCreationDTO, RewardCreatedResponseDTO } from '../../models/reward.model';
import { ErrorResponse } from '../../../../models/error.model';
import { HttpErrorResponse } from '@angular/common/http';
import {MatOption} from '@angular/material/core';
import {MatSelect} from '@angular/material/select';

@Component({
  selector: 'app-reward-create-form',
  standalone: true,
  imports: [
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    FormsModule,
    MatDatepickerModule,
    CommonModule,
    MatOption,
    MatSelect
  ],
  templateUrl: './reward-create-form.component.html',
  styleUrls: ['./reward-create-form.component.css']
})
export class RewardCreateFormComponent {
  @ViewChild('rewardForm') form!: NgForm;

  reward: RewardCreationDTO = {
    name: '',
    description: '',
    cost: 0,
    quantity: 0,
    membershipLevelRequired: ''
  };

  successMessage = signal<string | null>(null);
  errorMessage= signal<string | null>(null);

  constructor(private rewardService: RewardService) {}

  createReward() {
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.rewardService.createReward(this.reward).subscribe({
      next: (response: RewardCreatedResponseDTO) => {
        console.log(response);

        this.reward = {
          name: '',
          description: '',
          cost: 0,
          quantity: 0,
          membershipLevelRequired: ''
        };

        setTimeout(() => {
          this.form.resetForm(this.reward);
        }, 0);

        this.successMessage.set(`Recompensa creada exitosamente con ID: ${response.rewardId}`);
      },
      error: (error: HttpErrorResponse) => {
        if (error.status >= 400 && error.status < 500) {
          const errorResponse: ErrorResponse = error.error;
          this.errorMessage.set(errorResponse.message);
        } else {
          this.errorMessage.set('An unexpected error occurred. Please try again.');
        }
        console.error('An unexpected error occurred:', error);
      }
    });
  }
}
