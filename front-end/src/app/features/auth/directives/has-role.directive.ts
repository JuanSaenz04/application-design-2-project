import { Directive, input, TemplateRef, ViewContainerRef, effect, inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

@Directive({
  selector: '[appHasRole]',
  standalone: true,
})
export class HasRoleDirective {
  roles = input<string[]>([], { alias: 'appHasRole' });
  
  private authService = inject(AuthService);
  private templateRef = inject(TemplateRef<any>);
  private viewContainer = inject(ViewContainerRef);
  private hasView = false;

  constructor() {
    effect(() => {
      const shouldShow = this.checkRoles();
      
      if (shouldShow && !this.hasView) {
        this.viewContainer.createEmbeddedView(this.templateRef);
        this.hasView = true;
      } else if (!shouldShow && this.hasView) {
        this.viewContainer.clear();
        this.hasView = false;
      }
    });
  }

  private checkRoles(): boolean {
    const rolesArray = this.roles();
    if (!rolesArray || rolesArray.length === 0) {
      return true;
    }
    return rolesArray.some(role => this.authService.hasRole(role));
  }
}