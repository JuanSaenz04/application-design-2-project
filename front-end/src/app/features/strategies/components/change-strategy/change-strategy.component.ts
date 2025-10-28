import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { AvailableStrategiesDTO } from '../../models/strategy.model';
import { FormsModule } from '@angular/forms';
import { StrategyService } from '../../services/strategy.service';

@Component({
  selector: 'app-change-strategy',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './change-strategy.component.html',
  styleUrls: ['./change-strategy.component.css']
})
export class ChangeStrategyComponent implements OnInit {
    constructor(private strategyService: StrategyService) {}

    availableStrategies$!: Observable<AvailableStrategiesDTO>;
    selectedStrategy: string = '';

    ngOnInit(): void {
        this.availableStrategies$ = this.strategyService.getAvailableStrategies().pipe(
            tap(dto => {
                this.selectedStrategy = dto.activeStrategy;
            })
        );
    }

    onSubmit(): void {
        this.strategyService.setStrategy(this.selectedStrategy).subscribe({
            next: () => {
                alert('Strategy updated successfully!');
                this.availableStrategies$ = this.strategyService.getAvailableStrategies();
            },
            error:(error) => {
                console.error('Error updating strategy:', error);
                alert('Failed to update strategy. Please try again.');
            }
        });
    }
}