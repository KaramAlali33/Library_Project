import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class Login {
  private fb      = inject(FormBuilder);
  private auth    = inject(AuthService);
  private router  = inject(Router);
  private toast   = inject(ToastService);

  form: FormGroup = this.fb.group({
    username: ['', [Validators.required, Validators.minLength(3)]],
    password: ['', [Validators.required, Validators.minLength(4)]]
  });

  loading   = false;
  showPass  = false;

  get username() { return this.form.get('username')!; }
  get password() { return this.form.get('password')!; }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading = true;

    this.auth.login(this.form.value).subscribe({
      next: res => {
        this.loading = false;
        if (res.success) {
          this.toast.success(`مرحباً، ${res.data.fullName}!`);
          if (res.data.role === 'Admin') this.router.navigate(['/admin/dashboard']);
          else this.router.navigate(['/portal']);
        } else {
          this.toast.error(res.message || 'فشل تسجيل الدخول');
        }
      },
      error: err => {
        this.loading = false;
        const msg = err?.error?.message || 'اسم المستخدم أو كلمة المرور غير صحيحة';
        this.toast.error(msg);
      }
    });
  }
}
