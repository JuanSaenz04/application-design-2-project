import { Routes } from '@angular/router';
import { LoginFormComponent } from './login-form/login-form.component';
import { SignupFormComponent } from './signup-form/signup-form.component';
import { EventCreateFormComponent } from './event-create-form/event-create-form.component';
import { EventListComponent } from './event-list/event-list.component';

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
      path: 'events/create',
      component: EventCreateFormComponent
    },
    {
      path: 'events/list',
      component: EventListComponent
    }
];
