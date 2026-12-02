import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MemberService } from '../../../core/services/member.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-member-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './member-form.component.html',
  styleUrl: './member-form.component.css'
})
export class MemberForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private memberService = inject(MemberService);
  private toast = inject(ToastService);

  isEditMode = signal<boolean>(false);
  memberId = signal<number | null>(null);
  loading = signal<boolean>(false);
  submitting = signal<boolean>(false);

  form: FormGroup = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(3)]],
    email: ['', [Validators.required, Validators.email]],
    phone: ['', [Validators.required]],
    address: ['', [Validators.required]],
    status: ['Active', [Validators.required]]
  });

  get f() { return this.form.controls; }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.memberId.set(+id);
      this.loadMember(+id);
    }
  }

  loadMember(id: number): void {
    this.loading.set(true);
    this.memberService.getById(id).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success && res.data) {
          this.form.patchValue({
            fullName: res.data.fullName,
            email: res.data.email,
            phone: res.data.phone || '',
            address: res.data.address || '',
            status: res.data.status || 'Active'
          });
        }
      },
      error: () => {
        this.loading.set(false);
        this.toast.error('فشل تحميل بيانات العضو');
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    const val = this.form.value;

    if (this.isEditMode()) {
      this.memberService.update(this.memberId()!, val).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تم تحديث بيانات العضو بنجاح');
            this.router.navigate(['/admin/members']);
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
      this.memberService.create(val).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تمت إضافة العضو بنجاح');
            this.router.navigate(['/admin/members']);
          } else {
            this.toast.error(res.message || 'فشلت إضافة العضو');
          }
        },
        error: () => {
          this.submitting.set(false);
          this.toast.error('حدث خطأ أثناء إضافة العضو');
        }
      });
    }
  }
}
