import { Routes } from '@angular/router';
import { LoginFormComponent } from './features/auth/components/login-form/login-form.component';
import { SignupFormComponent } from './features/users/components/signup-form/signup-form.component';
import { AttractionsListComponent } from './features/attractions/components/attractions-list/attractions-list.component';
import { EventCreateFormComponent } from './features/events/components/event-create-form/event-create-form.component';
import { EventSummaryComponent } from './features/events/components/event-summary/event-summary.component';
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
import { MaintenanceCreateFormComponent } from './features/maintenance/components/maintenance-create-form/maintenance-create-form.component';
import { RankingScoreboardComponent } from './features/ranking/components/ranking-scoreboard/ranking-scoreboard.component';
import { RewardCreateFormComponent } from './features/rewards/components/reward-create-form/reward-create-form.component';
import { IncidentListComponent } from './features/incidents/components/incident-list/incident-list.component';
import { RewardDetailComponent } from './features/rewards/components/reward-detail/reward-detail.component';
import { IncidentDetailComponent } from './features/incidents/components/incident-detail/incident-detail.component';
import { IncidentEditFormComponent } from './features/incidents/components/incident-edit-form/incident-edit-form.component';
import { RewardSummaryComponent } from './features/rewards/components/reward-summary/reward-summary.component';
import { authGuard } from './features/auth/guards/auth.guard';
import { AttractionsReportComponent } from './features/access/components/attractions-report/attractions-report.component';
import { AttractionEditFormComponent } from './features/attractions/components/attraction-edit-form/attraction-edit-form.component';
import { MaintenanceListComponent } from './features/maintenance/maintenance-list/maintenance-list.component';
import { SetTimeComponent } from './features/time/components/set-time/set-time.component';
import { EventAttractionsComponent } from './features/events/components/event-attractions/event-attractions.component';
import { EventAddAttractionsComponent } from './features/events/components/event-add-attractions/event-add-attractions.component';
import { AccessAttractionComponent } from './features/access/components/access-attraction/access-attraction.component';
import { ExitAttractionComponent } from './features/access/components/exit-attraction/exit-attraction.component';
import { HomePageComponent } from './shared/components/home-page/home-page.component';
import {TransactionsSummaryComponent} from './features/transactions/components/transactions-summary/transactions-summary.component';

export const routes: Routes = [
    {
        path: '',
        component: HomePageComponent
    },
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
       component: AttractionsListComponent,
       canActivate: [authGuard]
    },
    {
        path: 'users-summary',
        component: UserSummaryComponent,
        canActivate: [authGuard]
    },
    {
        path: 'user-detail/:id',
        component: UserDetailComponent,
        canActivate: [authGuard]
    },
    {
        path: 'profile',
        component: ProfileComponent,
        canActivate: [authGuard]
    },
    {
        path: 'create-user',
        component: CreateUserComponent,
        canActivate: [authGuard]
    },
    {
      path: 'buy-ticket',
      component: BuyTicketComponent,
      canActivate: [authGuard]
    },
    {
      path: 'events/create',
      component: EventCreateFormComponent,
      canActivate: [authGuard]
    },
    {
      path: 'events-summary',
      component: EventSummaryComponent,
      canActivate: [authGuard]
    },
    {
      path: 'event-detail/:id',
      component: EventDetailComponent,
      canActivate: [authGuard]
    },
    {
      path: 'attractions/create',
      component: AttractionCreateFormComponent,
      canActivate: [authGuard]
    },
    {
      path: 'change-strategy',
      component: ChangeStrategyComponent,
      canActivate: [authGuard]
    },
    {
      path: 'attraction-detail/:id',
      component: AttractionDetailComponent,
      canActivate: [authGuard]
    },
    {
      path: 'ranking',
      component: RankingScoreboardComponent,
      canActivate: [authGuard]
    },
    {
      path: 'attractions/:id/create-incident',
      component: IncidentCreateFormComponent,
      canActivate: [authGuard]
    },
    {
      path: 'attractions/:id/create-maintenance',
      component: MaintenanceCreateFormComponent,
      canActivate: [authGuard]
    },
    {
      path: 'tickets-summary',
      component: TicketSummaryComponent,
      canActivate: [authGuard]
    },
    {
      path: 'ticket-detail/:id',
      component: TicketDetailComponent,
      canActivate: [authGuard]
    },
    {
      path: 'rewards/create',
      component: RewardCreateFormComponent,
      canActivate: [authGuard]
    },
    {
      path: 'rewards-summary',
      component: RewardSummaryComponent,
      canActivate: [authGuard]
    },
    {
      path: 'incidents',
      component: IncidentListComponent,
      canActivate: [authGuard]
    },
    {
      path: 'reward-detail/:id',
      component: RewardDetailComponent,
      canActivate: [authGuard]
    },
    {
      path: 'incident-detail/:id',
      component: IncidentDetailComponent,
      canActivate: [authGuard]
    },
    {
      path: 'incidents/:id/edit',
      component: IncidentEditFormComponent,
      canActivate: [authGuard]
    },
    {
      path: 'maintenance/create',
      component: MaintenanceCreateFormComponent,
      canActivate: [authGuard]
    },
    {
      path: 'maintenances',
      component: MaintenanceListComponent,
      canActivate: [authGuard]
    },
    {
      path: 'set-time',
      component: SetTimeComponent,
      canActivate: [authGuard]
    },
    {
      path: 'attractions-report',
      component: AttractionsReportComponent,
      canActivate: [authGuard]
    },
    {
      path: 'attractions/:id/edit',
      component: AttractionEditFormComponent,
      canActivate: [authGuard]
    },
    {
      path: 'event-attractions/:id',
      component: EventAttractionsComponent,
      canActivate: [authGuard]
    },
    {
      path: 'event-add-attractions',
      component: EventAddAttractionsComponent,
      canActivate: [authGuard]
    },
    {
        path: 'enter-attraction',
        component: AccessAttractionComponent,
        canActivate: [authGuard]
    },
    {
        path: 'exit-attraction',
        component: ExitAttractionComponent,
        canActivate: [authGuard]
    },
    {
      path: 'transactions-summary',
      component: TransactionsSummaryComponent,
      canActivate: [authGuard]
    }
];
