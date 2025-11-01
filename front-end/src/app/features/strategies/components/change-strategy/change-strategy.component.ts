import { CommonModule } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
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
    successMessage = signal<string | null>(null);
    errorMessage = signal<string | null>(null);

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
                this.successMessage.set('Estrategia actualizada correctamente!');
                this.errorMessage.set(null);
                this.availableStrategies$ = this.strategyService.getAvailableStrategies();
            },
            error:(error) => {
                this.errorMessage.set('Ha ocurrido un error al actualizar la estrategia: ' + error.message);
                this.successMessage.set(null);
            }
        });
    }
}