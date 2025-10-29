import { Routes } from '@angular/router';
import { LoginFormComponent } from './features/auth/components/login-form/login-form.component';
import { SignupFormComponent } from './features/users/components/signup-form/signup-form.component';
import { AttractionsListComponent } from './features/attractions/components/attractions-list/attractions-list.component';
import { EventCreateFormComponent } from './features/events/components/event-create-form/event-create-form.component';
import { EventListComponent } from './features/events/components/event-list/event-list.component';
import { EventDetailComponent } from './features/events/components/event-detail/event-detail.component';
import { UserSummaryComponent } from './features/users/components/user-summary/user-summary.component';
import { UserDetailComponent } from './features/users/components/user-detail/user-detail.component';
import { ProfileComponent } from './features/users/components/profile/profile.component';
import { CreateUserComponent } from './features/users/components/create-user/create-user.component';
import { BuyTicketComponent } from './features/tickets/components/buy-ticket/buy-ticket.component';
import { TicketSummaryComponent } from './features/tickets/components/ticket-summary/ticket-summary.component';
import { TicketDetailComponent } from './features/tickets/components/ticket-detail/ticket-detail.component';
import { AttractionCreateFormComponent } from './features/attractions/components/attraction-create-form/attraction-create-form.component';
import { ChangeStrategyComponent } from './features/strategies/components/change-strategy/change-strategy.component';
import { AttractionDetailComponent } from './features/attractions/components/attraction-detail/attraction-detail.component';
import { IncidentCreateFormComponent } from './features/attractions/components/incident-create-form/incident-create-form.component';
import { RankingScoreboardComponent } from './features/ranking/components/ranking-scoreboard/ranking-scoreboard.component';
import { RewardCreateFormComponent } from './features/rewards/components/reward-create-form/reward-create-form.component';
import {RewardSummaryComponent} from './features/rewards/components/reward-summary/reward-summary.component';
import { IncidentListComponent } from './features/incidents/components/incident-list/incident-list.component';
import {RewardDetailComponent} from './features/rewards/components/reward-detail/reward-detail.component';
import { IncidentDetailComponent } from './features/incidents/components/incident-detail/incident-detail.component';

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
    },
    {
      path: 'events/create',
      component: EventCreateFormComponent
    },
    {
      path: 'events/list',
      component: EventListComponent
    },
    {
      path: 'event-detail/:id',
      component: EventDetailComponent
    },
    {
      path: 'attractions/create',
      component: AttractionCreateFormComponent
    },
    {
        path: 'change-strategy',
        component: ChangeStrategyComponent
    },
    {
      path: 'attraction-detail/:id',
      component: AttractionDetailComponent
    },
    {
      path: 'ranking',
      component: RankingScoreboardComponent
    },
    {
      path: 'attractions/:id/incidents/create',
      component: IncidentCreateFormComponent
    },
    {
      path: 'ticket-summary',
      component: TicketSummaryComponent
    },
    {
      path: 'ticket-detail/:id',
      component: TicketDetailComponent
    },
    {
      path: 'rewards/create',
      component: RewardCreateFormComponent
    },
    {
      path: 'rewards-summary',
      component: RewardSummaryComponent
    },
    {
      path: 'incidents',
      component: IncidentListComponent
    },
    {
      path: 'rewards-detail/:id',
      component: RewardDetailComponent
    },
    {
      path: 'incident-detail/:id',
      component: IncidentDetailComponent
    }
];
