import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { Router } from '@angular/router';
import { ToastComponent } from '../../components/toast/toast.component';

@Component({
  selector: 'app-member-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive, ToastComponent],
  templateUrl: './member-layout.component.html',
  styleUrl: './member-layout.component.css'
})
export class MemberLayout {
  auth   = inject(AuthService);
  toast  = inject(ToastService);
  router = inject(Router);

  logout(): void {
    const name = this.auth.currentUser()?.fullName || 'العضو';
    this.auth.logout();
    this.toast.info(`وداعاً، ${name}!`);
    this.router.navigate(['/login']);
  }
}
