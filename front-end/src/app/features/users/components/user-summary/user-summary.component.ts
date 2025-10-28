import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { UserSummaryDTO } from '../../models/user.model';
import { UserService } from '../../services/user.service';

@Component({
  selector: 'app-user-summary',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './user-summary.component.html',
  styleUrl: './user-summary.component.css'
})
export class UserSummaryComponent implements OnInit {
  users$!: Observable<UserSummaryDTO[]>;

  constructor(private userService: UserService) { }

  ngOnInit(): void {
    this.users$ = this.userService.getUsersSummary();
  }
}
