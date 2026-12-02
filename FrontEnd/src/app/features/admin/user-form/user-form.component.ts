import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { UserService } from '../../../core/services/user.service';
import { MemberService } from '../../../core/services/member.service';
import { ToastService } from '../../../core/services/toast.service';
import { Member } from '../../../models/member.model';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './user-form.component.html',
  styleUrl: './user-form.component.css'
})
export class UserForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private userService = inject(UserService);
  private memberService = inject(MemberService);
  private toast = inject(ToastService);

  isEditMode = signal<boolean>(false);
  loginId = signal<number | null>(null);
  loading = signal<boolean>(false);
  submitting = signal<boolean>(false);
  members = signal<Member[]>([]);

  form: FormGroup = this.fb.group({
    username: ['', [Validators.required, Validators.minLength(3)]],
    password: ['', [Validators.minLength(6)]],
    roleId: [1, [Validators.required]],
    memberId: ['']
  });

  get f() { return this.form.controls; }

  ngOnInit(): void {
    this.memberService.getAll().subscribe(res => {
      if (res.success && res.data) this.members.set(res.data);
    });

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.loginId.set(+id);
      this.loadUser(+id);
    } else {
      this.form.get('password')?.setValidators([Validators.required, Validators.minLength(6)]);
    }
  }

  loadUser(id: number): void {
    this.loading.set(true);
    this.userService.getById(id).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success && res.data) {
          this.form.patchValue({
            username: res.data.username,
            roleId: res.data.roleId,
            memberId: res.data.memberId || ''
          });
        }
      },
      error: () => {
        this.loading.set(false);
        this.toast.error('فشل تحميل بيانات الحساب');
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    const formVal = this.form.value;
    const req: any = {
      username: formVal.username,
      roleId: +formVal.roleId,
      memberId: formVal.memberId ? +formVal.memberId : null
    };
    if (formVal.password) {
      req.password = formVal.password;
    }

    if (this.isEditMode()) {
      this.userService.update(this.loginId()!, req).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تم تحديث بيانات الحساب بنجاح');
            this.router.navigate(['/admin/users']);
          } else {
            this.toast.error(res.message || 'فشل التحديث');
          }
        },
        error: () => {
          this.submitting.set(false);
          this.toast.error('حدث خطأ أثناء التحديث');
        }
      });
    } else {
      this.userService.create(req).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تم إنشاء حساب المستخدم بنجاح');
            this.router.navigate(['/admin/users']);
          } else {
            this.toast.error(res.message || 'فشل إنشاء الحساب');
          }
        },
        error: () => {
          this.submitting.set(false);
          this.toast.error('حدث خطأ أثناء الإنشاء');
        }
      });
    }
  }
}
