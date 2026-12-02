import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CategoryService } from '../../../core/services/category.service';
import { ToastService } from '../../../core/services/toast.service';
import { Category } from '../../../models/category.model';

@Component({
  selector: 'app-category-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './category-list.component.html',
  styleUrl: './category-list.component.css'
})
export class CategoryList implements OnInit {
  private categoryService = inject(CategoryService);
  private toast = inject(ToastService);

  categories = signal<Category[]>([]);
  loading = signal<boolean>(true);
  searchTerm = signal<string>('');

  filteredCategories = computed(() => {
    const query = this.searchTerm().trim().toLowerCase();
    const list = this.categories();
    if (!query) return list;
    return list.filter(c =>
      c.name.toLowerCase().includes(query) ||
      (c.description && c.description.toLowerCase().includes(query))
    );
  });

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.loading.set(true);
    this.categoryService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.categories.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('فشل تحميل قائمة التصنيفات');
        this.loading.set(false);
      }
    });
  }

  deleteCategory(cat: Category): void {
    if (confirm(`هل أنت متأكد من حذف تصنيف "${cat.name}"؟`)) {
      this.categoryService.delete(cat.categoryId).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم حذف التصنيف بنجاح');
            this.categories.update(list => list.filter(c => c.categoryId !== cat.categoryId));
          } else {
            this.toast.error(res.message || 'فشل حذف التصنيف');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الحذف')
      });
    }
  }
}
