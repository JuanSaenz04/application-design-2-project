import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { RouterModule } from '@angular/router';
import { Observable } from 'rxjs';
import { switchMap } from 'rxjs/operators';
import { CommonModule } from '@angular/common';
import { AttractionDetailDTO } from '../../models/attraction.model';
import { AttractionService } from '../../services/attraction.service';
import { IncidentListComponent } from '../../../incidents/components/incident-list/incident-list.component';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { HasRoleDirective } from '../../../auth/directives/has-role.directive';

@Component({
  selector: 'app-attraction-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, IncidentListComponent, MatCardModule, MatDividerModule, MatIconModule, MatButtonModule, HasRoleDirective],
  templateUrl: './attraction-detail.component.html',
  styleUrls: ['./attraction-detail.component.css']
})
export class AttractionDetailComponent implements OnInit {
  attraction$!: Observable<AttractionDetailDTO>;

  constructor(
    private route: ActivatedRoute,
    private attractionService: AttractionService
  ) { }

  ngOnInit(): void {
    this.attraction$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if (id) {
          return this.attractionService.getAttractionById(id);
        }
        return new Observable<AttractionDetailDTO>();
      })
    );
  }
}
