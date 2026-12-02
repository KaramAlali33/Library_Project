import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CategoryService } from '../../../core/services/category.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-category-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './category-form.component.html',
  styleUrl: './category-form.component.css'
})
export class CategoryForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private categoryService = inject(CategoryService);
  private toast = inject(ToastService);

  isEditMode = signal<boolean>(false);
  categoryId = signal<number | null>(null);
  loading = signal<boolean>(false);
  submitting = signal<boolean>(false);

  form: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    description: ['']
  });

  get f() { return this.form.controls; }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.categoryId.set(+id);
      this.loadCategory(+id);
    }
  }

  loadCategory(id: number): void {
    this.loading.set(true);
    this.categoryService.getById(id).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success && res.data) {
          this.form.patchValue({
            name: res.data.name,
            description: res.data.description || ''
          });
        }
      },
      error: () => {
        this.loading.set(false);
        this.toast.error('فشل تحميل بيانات التصنيف');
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
      this.categoryService.update(this.categoryId()!, val).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تم تحديث التصنيف بنجاح');
            this.router.navigate(['/admin/categories']);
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
      this.categoryService.create(val).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تمت إضافة التصنيف بنجاح');
            this.router.navigate(['/admin/categories']);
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
