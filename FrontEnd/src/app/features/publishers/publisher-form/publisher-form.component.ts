import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { PublisherService } from '../../../core/services/publisher.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-publisher-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './publisher-form.component.html',
  styleUrl: './publisher-form.component.css'
})
export class PublisherForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private publisherService = inject(PublisherService);
  private toast = inject(ToastService);

  isEditMode = signal<boolean>(false);
  publisherId = signal<number | null>(null);
  loading = signal<boolean>(false);
  submitting = signal<boolean>(false);

  form: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    address: [''],
    phone: ['']
  });

  get f() { return this.form.controls; }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.publisherId.set(+id);
      this.loadPublisher(+id);
    }
  }

  loadPublisher(id: number): void {
    this.loading.set(true);
    this.publisherService.getById(id).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success && res.data) {
          this.form.patchValue({
            name: res.data.name,
            address: res.data.address || '',
            phone: res.data.phone || ''
          });
        }
      },
      error: () => {
        this.loading.set(false);
        this.toast.error('فشل تحميل بيانات دار النشر');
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
      this.publisherService.update(this.publisherId()!, val).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تم تحديث بيانات دار النشر بنجاح');
            this.router.navigate(['/admin/publishers']);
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
      this.publisherService.create(val).subscribe({
        next: res => {
          this.submitting.set(false);
          if (res.success) {
            this.toast.success('تمت إضافة دار النشر بنجاح');
            this.router.navigate(['/admin/publishers']);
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
