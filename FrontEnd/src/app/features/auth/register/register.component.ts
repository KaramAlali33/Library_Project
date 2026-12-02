import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class Register {
  private fb     = inject(FormBuilder);
  private auth   = inject(AuthService);
  private router = inject(Router);
  private toast  = inject(ToastService);

  form: FormGroup = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(3)]],
    email:    ['', [Validators.required, Validators.email]],
    phone:    ['', [Validators.required, Validators.pattern(/^[0-9+\-\s]{7,15}$/)]],
    address:  ['', [Validators.required]],
    username: ['', [Validators.required, Validators.minLength(3), Validators.pattern(/^[a-zA-Z0-9_]+$/)]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  loading  = false;
  showPass = false;

  get f() { return this.form.controls; }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading = true;

    this.auth.register(this.form.value).subscribe({
      next: res => {
        this.loading = false;
        if (res.success) {
          this.toast.success('تم التسجيل بنجاح! مرحباً بك في مدارك');
          this.router.navigate(['/portal']);
        } else {
          this.toast.error(res.message || 'فشل التسجيل');
        }
      },
      error: err => {
        this.loading = false;
        const msg = err?.error?.message || 'حدث خطأ أثناء التسجيل، حاول مرة أخرى';
        this.toast.error(msg);
      }
    });
  }
}
