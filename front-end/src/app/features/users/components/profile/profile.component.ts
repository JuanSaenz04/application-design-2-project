import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { Observable, take } from 'rxjs';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserDetailDTO, UserModificationDTO } from '../../models/user.model';
import { UserService } from '../../services/user.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.css']
})
export class ProfileComponent implements OnInit {
  user$!: Observable<UserDetailDTO>;
  isModifying: WritableSignal<boolean> = signal(false);
  modifiedUser: UserModificationDTO = {
    email: '',
    firstName: '',
    lastName: '',
  }

  constructor(private userService: UserService) { }

  ngOnInit(): void {
    this.user$ = this.userService.getUserProfile();
  }

  onEditProfile() {
    this.user$.pipe(take(1)).subscribe(user => {
      this.modifiedUser = { ...user };
      this.isModifying.set(true);
    });
  }

  onSaveProfile() {
    if (this.modifiedUser) {
      this.userService.updateUserProfile(this.modifiedUser).subscribe(() => {
        this.isModifying.set(false);
        this.user$ = this.userService.getUserProfile();
      });
    }
  }

  onCancelEdit() {
    this.isModifying.set(false);
  }
}
