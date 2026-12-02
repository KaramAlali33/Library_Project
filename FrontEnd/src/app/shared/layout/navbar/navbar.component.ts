import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css'
})
export class Navbar {
  auth   = inject(AuthService);
  toast  = inject(ToastService);
  router = inject(Router);

  logout(): void {
    const name = this.auth.currentUser()?.fullName || 'المستخدم';
    this.auth.logout();
    this.toast.info(`وداعاً، ${name}!`);
    this.router.navigate(['/login']);
  }
}
