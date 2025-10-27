import { Routes } from '@angular/router';
import { LoginFormComponent } from './login-form/login-form.component';
import { SignupFormComponent } from './signup-form/signup-form.component';
import { UserSummaryComponent } from './users/user-summary/user-summary.component';
import { UserDetailComponent } from './users/user-detail/user-detail.component';
import { ProfileComponent } from './users/profile/profile.component';
import { CreateUserComponent } from './users/create-user/create-user.component';
import { BuyTicketComponent } from './tickets/buy-ticket/buy-ticket.component';

export const routes: Routes = [
    {
       path: 'login',
       component: LoginFormComponent
    },
    {
        path: 'signup',
        component: SignupFormComponent
    },
    {
        path: 'users-summary',
        component: UserSummaryComponent
    },
    {
        path: 'user-detail/:id',
        component: UserDetailComponent
    },
    {
        path: 'profile',
        component: ProfileComponent
    },
    {
        path: 'create-user',
        component: CreateUserComponent
    },
    {
      path: 'buy-ticket',
      component: BuyTicketComponent
    }
];
