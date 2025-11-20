import { Injectable } from '@angular/core';

export type ErrorKey =
  | 'AUTH_EMAIL_IN_USE'
  | 'AUTH_INVALID_CREDENTIALS'
  | 'ACCESS_NO_VALID_QR_TICKET'
  | 'ATTRACTION_NOT_ACCEPTING_VISITORS'
  | 'INVALID_TICKET_DATE'
  | 'MINIMUM_AGE_NOT_MET'
  | 'INVALID_TICKET_FOR_ATTRACTION'
  | 'TICKET_ALREADY_USED'
  | 'ATTRACTION_ACCESS_DENIED'
  | 'ATTRACTION_CAPACITY_FULL'
  | 'ATTRACTION_NAME_DUPLICATE'
  | 'USER_NOT_FOUND'
  | 'MISSING_FIELDS'
  | 'MISSING_BIRTHDATE'
  | 'INSUFFICIENT_POINTS'
  | 'INSUFFICIENT_MEMBERSHIP_LEVEL'
  | 'NO_REWARDS_AVAILABLE'
  | 'GENERIC_INVALID_DATA'
  | 'GENERIC_UNAUTHORIZED'
  | 'GENERIC_UNAUTHENTICATED'
  | 'GENERIC_NOT_FOUND'
  | 'GENERIC_SERVER_ERROR'
  | 'GENERIC_UNKNOWN';

@Injectable({
  providedIn: 'root'
})
export class ErrorMessageService {

  constructor() { }

  private errorMap = new Map<ErrorKey, string>([
    ['AUTH_EMAIL_IN_USE', 'El correo electrónico ya está en uso. Por favor, utiliza otro correo.'],
    ['AUTH_INVALID_CREDENTIALS', 'Credenciales inválidas. Por favor, verifica tu correo electrónico y contraseña.'],
    ['ACCESS_NO_VALID_QR_TICKET', 'No se encontró un ticket válido asociado a la pulsera NFC.'],
    ['ATTRACTION_NOT_ACCEPTING_VISITORS', 'La atracción no está aceptando visitantes en este momento.'],
    ['INVALID_TICKET_DATE', 'El ticket no es válido para la fecha actual.'],
    ['MINIMUM_AGE_NOT_MET', 'No se cumple con la edad mínima requerida para acceder a esta atracción.'],
    ['INVALID_TICKET_FOR_ATTRACTION', 'El ticket proporcionado no provee acceso a esta atracción.'],
    ['TICKET_ALREADY_USED', 'El ticket se encuentra en uso. Debes salir de la atracción antes de ingresar en otra'],
    ['ATTRACTION_ACCESS_DENIED', 'Acceso denegado a la atracción. Por favor, verifica los requisitos de acceso.'],
    ['ATTRACTION_CAPACITY_FULL', 'La capacidad máxima de la atracción ha sido alcanzada. No permite nuevos ingresos.'],
    ['ATTRACTION_NAME_DUPLICATE', 'El nombre de la atracción ya existe. Por favor, elige otro nombre.'],
    ['USER_NOT_FOUND', 'Usuario no encontrado. Por favor, verifica los datos ingresados.'],
    ['MISSING_FIELDS', 'Faltan campos obligatorios. Por favor, completa todos los campos requeridos de forma correcta.'],
    ['MISSING_BIRTHDATE', 'La fecha de nacimiento es obligatoria para el rol de Visitante. Por favor, ingresa una fecha válida.'],
    ['INSUFFICIENT_POINTS', 'No tienes puntos suficientes para canjear esta recompensa.'],
    ['INSUFFICIENT_MEMBERSHIP_LEVEL', 'Tu nivel de membresía no es suficiente para canjear esta recompensa.'],
    ['NO_REWARDS_AVAILABLE', 'No hay recompensas de este tipo disponibles en este momento. Por favor, vuelve más tarde.'],
    ['GENERIC_INVALID_DATA', 'Los datos proporcionados son inválidos. Por favor, verifica e intenta nuevamente.'],
    ['GENERIC_UNAUTHORIZED', 'No tienes permiso para realizar esta acción.'],
    ['GENERIC_UNAUTHENTICATED', 'Por favor, inicia sesión para realizar esta acción.'],
    ['GENERIC_NOT_FOUND', 'El recurso solicitado no fue encontrado.'],
    ['GENERIC_SERVER_ERROR', 'Ocurrió un error en el servidor. Por favor, intenta nuevamente más tarde.'],
    ['GENERIC_UNKNOWN', 'Ocurrió un error desconocido. Por favor, intenta nuevamente.']
  ]);

  getMessage(key: ErrorKey): string {
    return this.errorMap.get(key) || this.errorMap.get('GENERIC_UNKNOWN')!;
  }

  getGenericMessage(status: number) : string {
    switch (status) {
      case 400:
        return this.getMessage('GENERIC_INVALID_DATA');
      case 401:
        return this.getMessage('GENERIC_UNAUTHENTICATED');
      case 403:
        return this.getMessage('GENERIC_UNAUTHORIZED');
      case 404:
        return this.getMessage('GENERIC_NOT_FOUND');
      case 500:
        return this.getMessage('GENERIC_SERVER_ERROR');
      default:
        return this.getMessage('GENERIC_UNKNOWN');
    }
  }
}
