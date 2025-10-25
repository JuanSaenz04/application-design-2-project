import { Routes } from '@angular/router';
import { LoginFormComponent } from './login-form/login-form.component';
import { SignupFormComponent } from './signup-form/signup-form.component';
import { AttractionsListComponent } from './attractions-list/attractions-list.component';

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
       path: 'attractions',
       component: AttractionsListComponent
    }
];
