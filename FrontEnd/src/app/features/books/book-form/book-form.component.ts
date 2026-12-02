import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { BookService } from '../../../core/services/book.service';
import { CategoryService } from '../../../core/services/category.service';
import { AuthorService } from '../../../core/services/author.service';
import { PublisherService } from '../../../core/services/publisher.service';
import { ToastService } from '../../../core/services/toast.service';
import { Category } from '../../../models/category.model';
import { Author } from '../../../models/author.model';
import { Publisher } from '../../../models/publisher.model';

@Component({
  selector: 'app-book-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './book-form.component.html',
  styleUrl: './book-form.component.css'
})
export class BookForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private bookService = inject(BookService);
  private categoryService = inject(CategoryService);
  private authorService = inject(AuthorService);
  private publisherService = inject(PublisherService);
  private toast = inject(ToastService);

  isEditMode = signal<boolean>(false);
  bookId = signal<number | null>(null);
  loading = signal<boolean>(false);
  submitting = signal<boolean>(false);

  categories = signal<Category[]>([]);
  authors = signal<Author[]>([]);
  publishers = signal<Publisher[]>([]);

  selectedAuthorIds = signal<number[]>([]);
  coverFile: File | null = null;
  coverPreviewUrl = signal<string | null>(null);

  form: FormGroup = this.fb.group({
    title: ['', [Validators.required, Validators.minLength(2)]],
    isbn: ['', [Validators.required, Validators.minLength(5)]],
    publicationYear: [new Date().getFullYear(), [Validators.required, Validators.min(1000), Validators.max(2100)]],
    totalCopies: [1, [Validators.required, Validators.min(1)]],
    availableCopies: [1, [Validators.required, Validators.min(0)]],
    categoryId: ['', [Validators.required]],
    publisherId: ['', [Validators.required]],
    isFeatured: [false],
    description: ['']
  });

  get f() { return this.form.controls; }

  ngOnInit(): void {
    this.loadDropdownData();

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.bookId.set(+id);
      this.loadBookData(+id);
    }
  }

  loadDropdownData(): void {
    this.categoryService.getAll().subscribe(res => {
      if (res.success && res.data) this.categories.set(res.data);
    });

    this.authorService.getAll().subscribe(res => {
      if (res.success && res.data) this.authors.set(res.data);
    });

    this.publisherService.getAll().subscribe(res => {
      if (res.success && res.data) this.publishers.set(res.data);
    });
  }

  loadBookData(id: number): void {
    this.loading.set(true);
    this.bookService.getById(id).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success && res.data) {
          const b = res.data;
          this.form.patchValue({
            title: b.title,
            isbn: b.isbn,
            publicationYear: b.publicationYear || 2024,
            totalCopies: b.totalCopies,
            availableCopies: b.availableCopies,
            categoryId: b.categoryId,
            publisherId: b.publisherId,
            isFeatured: (b.isFeatured || 0) === 1,
            description: b.description || ''
          });

          if (b.authors) {
            this.selectedAuthorIds.set(b.authors.map(a => a.authorId));
          }

          if (b.coverImage) {
            this.coverPreviewUrl.set(this.bookService.getCoverUrl(b.coverImage));
          }
        }
      },
      error: () => {
        this.loading.set(false);
        this.toast.error('فشل تحميل بيانات الكتاب');
      }
    });
  }

  onAuthorToggle(authorId: number): void {
    const current = this.selectedAuthorIds();
    if (current.includes(authorId)) {
      this.selectedAuthorIds.set(current.filter(id => id !== authorId));
    } else {
      this.selectedAuthorIds.set([...current, authorId]);
    }
  }

  isAuthorSelected(authorId: number): boolean {
    return this.selectedAuthorIds().includes(authorId);
  }

  onFileSelected(event: any): void {
    const file = event.target.files?.[0];
    if (file) {
      this.coverFile = file;
      const reader = new FileReader();
      reader.onload = () => this.coverPreviewUrl.set(reader.result as string);
      reader.readAsDataURL(file);
    }
  }

  removeCover(): void {
    this.coverFile = null;
    this.coverPreviewUrl.set(null);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toast.warning('يرجى التأكد من ملء جميع الحقول المطلوبة بشكل صحيح');
      return;
    }

    if (this.selectedAuthorIds().length === 0) {
      this.toast.warning('يرجى اختيار مؤلف واحد على الأقل للكتاب');
      return;
    }

    this.submitting.set(true);
    const formVal = this.form.value;

    if (this.isEditMode()) {
      // Update
      const id = this.bookId()!;
      this.bookService.update(id, {
        title: formVal.title,
        isbn: formVal.isbn,
        description: formVal.description || '',
        coverImage: '',
        publicationYear: +formVal.publicationYear,
        totalCopies: +formVal.totalCopies,
        availableCopies: +formVal.availableCopies,
        isFeatured: formVal.isFeatured ? 1 : 0,
        categoryId: +formVal.categoryId,
        publisherId: +formVal.publisherId,
        authorIds: this.selectedAuthorIds()
      }).subscribe({
        next: res => {
          if (res.success) {
            // Upload cover if new file selected
            if (this.coverFile) {
              this.uploadBookCover(id, () => {
                this.toast.success('تم تحديث بيانات الكتاب والغلاف بنجاح');
                this.router.navigate(['/admin/books']);
              });
            } else {
              this.submitting.set(false);
              this.toast.success('تم تحديث بيانات الكتاب بنجاح');
              this.router.navigate(['/admin/books']);
            }
          } else {
            this.submitting.set(false);
            this.toast.error(res.message || 'فشل تحديث الكتاب');
          }
        },
        error: () => {
          this.submitting.set(false);
          this.toast.error('حدث خطأ أثناء حفظ التعديلات');
        }
      });
    } else {
      // Create
      this.bookService.create({
        title: formVal.title,
        isbn: formVal.isbn,
        description: formVal.description || '',
        coverImage: '',
        publicationYear: +formVal.publicationYear,
        totalCopies: +formVal.totalCopies,
        isFeatured: formVal.isFeatured ? 1 : 0,
        categoryId: +formVal.categoryId,
        publisherId: +formVal.publisherId,
        authorIds: this.selectedAuthorIds()
      }).subscribe({
        next: res => {
          if (res.success && res.data?.bookId) {
            const newId = res.data.bookId;
            if (this.coverFile) {
              this.uploadBookCover(newId, () => {
                this.toast.success('تم إضافة الكتاب ورفع الغلاف بنجاح');
                this.router.navigate(['/admin/books']);
              });
            } else {
              this.submitting.set(false);
              this.toast.success('تمت إضافة الكتاب بنجاح');
              this.router.navigate(['/admin/books']);
            }
          } else {
            this.submitting.set(false);
            this.toast.error(res.message || 'فشلت إضافة الكتاب');
          }
        },
        error: () => {
          this.submitting.set(false);
          this.toast.error('حدث خطأ أثناء إضافة الكتاب');
        }
      });
    }
  }

  private uploadBookCover(id: number, onDone: () => void): void {
    if (!this.coverFile) {
      onDone();
      return;
    }
    this.bookService.uploadCover(id, this.coverFile).subscribe({
      next: () => {
        this.submitting.set(false);
        onDone();
      },
      error: () => {
        this.submitting.set(false);
        this.toast.warning('تم حفظ الكتاب ولكن فشل رفع صورة الغلاف');
        this.router.navigate(['/admin/books']);
      }
    });
  }
}
