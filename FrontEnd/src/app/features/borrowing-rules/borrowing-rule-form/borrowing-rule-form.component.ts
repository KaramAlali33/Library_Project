import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { BorrowingRuleService } from '../../../core/services/borrowing-rule.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-borrowing-rule-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './borrowing-rule-form.component.html',
  styleUrl: './borrowing-rule-form.component.css'
})
export class BorrowingRuleForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private ruleService = inject(BorrowingRuleService);
  private toast = inject(ToastService);

  isEditMode = signal<boolean>(false);
  ruleId = signal<number | null>(null);
  loading = signal<boolean>(false);
  submitting = signal<boolean>(false);

  form: FormGroup = this.fb.group({
    ruleName: ['', [Validators.required, Validators.minLength(3)]],
    maxBorrowDays: [14, [Validators.required, Validators.min(1), Validators.max(90)]],
    maxBooksPerMember: [3, [Validators.required, Validators.min(1), Validators.max(20)]],
    finePerDay: [1, [Validators.required, Validators.min(0)]],
    isActive: [true]
  });

  get f() { return this.form.controls; }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.ruleId.set(+id);
      this.loadRule(+id);
    }
  }

  loadRule(id: number): void {
    this.loading.set(true);
    this.ruleService.getById(id).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success && res.data) {
          this.form.patchValue({
            ruleName: res.data.ruleName,
            maxBorrowDays: res.data.maxBorrowDays,
            maxBooksPerMember: res.data.maxBooksPerMember,
            finePerDay: res.data.finePerDay,
            isActive: res.data.isActive === 1
          });
        }
      },
      error: () => {
        this.loading.set(false);
        this.toast.error('فشل تحميل بيانات قاعدة الإعارة');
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
    const req = {
      ruleName: formVal.ruleName,
      maxBorrowDays: +formVal.maxBorrowDays,
      maxBooksPerMember: +formVal.maxBooksPerMember,
      finePerDay: +formVal.finePerDay,
      isActive: formVal.isActive ? 1 : 0
    };

    if (this.isEditMode()) {
      this.ruleService.update(this.ruleId()!, req).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تم تحديث قاعدة الإعارة بنجاح');
            this.router.navigate(['/admin/borrowing-rules']);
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
      this.ruleService.create(req).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تمت إضافة قاعدة الإعارة بنجاح');
            this.router.navigate(['/admin/borrowing-rules']);
          } else {
            this.toast.error(res.message || 'فشلت الإضافة');
          }
        },
        error: () => {
          this.submitting.set(false);
          this.toast.error('حدث خطأ أثناء الإضافة');
        }
      });
    }
  }
}
