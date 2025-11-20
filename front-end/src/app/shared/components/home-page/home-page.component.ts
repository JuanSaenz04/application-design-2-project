import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatGridListModule } from '@angular/material/grid-list';
import { HasRoleDirective } from '../../../features/auth/directives/has-role.directive';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatGridListModule,
    HasRoleDirective
  ],
  templateUrl: './home-page.component.html',
  styleUrl: './home-page.component.css'
})
export class HomePageComponent {
  features = [
    {
      title: 'Atracciones',
      description: 'Explora nuestras emocionantes atracciones y vive experiencias inolvidables',
      icon: 'attractions',
      route: '/attractions',
      roles: ['Administrator', 'Operator', 'Visitor']
    },
    {
      title: 'Eventos Especiales',
      description: 'Descubre eventos exclusivos y actividades especiales durante tu visita',
      icon: 'event',
      route: '/events-summary',
      roles: ['Administrator', 'Operator', 'Visitor']
    },
    {
      title: 'Entradas',
      description: 'Compra tus entradas y planifica tu visita al parque',
      icon: 'confirmation_number',
      route: '/buy-ticket',
      roles: ['Administrator', 'Operator', 'Visitor']
    },
    {
      title: 'Ranking',
      description: 'Consulta el ranking de visitantes y gana recompensas por tu participación',
      icon: 'leaderboard',
      route: '/ranking',
      roles: ['Administrator']
    }
  ];
}
