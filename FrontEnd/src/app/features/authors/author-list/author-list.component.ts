import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthorService } from '../../../core/services/author.service';
import { ToastService } from '../../../core/services/toast.service';
import { Author } from '../../../models/author.model';

@Component({
  selector: 'app-author-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './author-list.component.html',
  styleUrl: './author-list.component.css'
})
export class AuthorList implements OnInit {
  private authorService = inject(AuthorService);
  private toast = inject(ToastService);

  authors = signal<Author[]>([]);
  loading = signal<boolean>(true);
  searchTerm = signal<string>('');

  filteredAuthors = computed(() => {
    const query = this.searchTerm().trim().toLowerCase();
    const list = this.authors();
    if (!query) return list;
    return list.filter(a =>
      a.name.toLowerCase().includes(query) ||
      (a.biography && a.biography.toLowerCase().includes(query))
    );
  });

  ngOnInit(): void {
    this.loadAuthors();
  }

  loadAuthors(): void {
    this.loading.set(true);
    this.authorService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.authors.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('فشل تحميل قائمة المؤلفين');
        this.loading.set(false);
      }
    });
  }

  deleteAuthor(author: Author): void {
    if (confirm(`هل أنت متأكد من حذف المؤلف "${author.name}"؟`)) {
      this.authorService.delete(author.authorId).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم حذف المؤلف بنجاح');
            this.authors.update(list => list.filter(a => a.authorId !== author.authorId));
          } else {
            this.toast.error(res.message || 'فشل حذف المؤلف');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الحذف')
      });
    }
  }
}
