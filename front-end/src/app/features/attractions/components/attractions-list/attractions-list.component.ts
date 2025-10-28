import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AttractionSummary } from '../../models/attraction.model';
import { AttractionService } from '../../services/attraction.service';

@Component({
  selector: 'app-attractions-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './attractions-list.component.html',
  styleUrls: ['./attractions-list.component.css']
})
export class AttractionsListComponent implements OnInit {
  displayedColumns: string[] = ['Name', 'Type', 'Capacity', 'IsActive', 'actions'];
  dataSource: AttractionSummary[] = [];
  loading = false;
  error: string | null = null;

  constructor(
    private attractionService: AttractionService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.fetchAttractions();
  }

  fetchAttractions(): void {
    this.loading = true;
    this.error = null;

    this.attractionService.getAttractions().subscribe({
      next: (items) => {
        this.dataSource = items ?? [];
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.error = 'Error loading attractions.';
        this.loading = false;
      }
    });
  }

  onCreate(): void {
    this.router.navigate(['/attractions/new']);
  }
}
