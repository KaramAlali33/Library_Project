import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { PublisherService } from '../../../core/services/publisher.service';
import { ToastService } from '../../../core/services/toast.service';
import { Publisher } from '../../../models/publisher.model';

@Component({
  selector: 'app-publisher-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './publisher-list.component.html',
  styleUrl: './publisher-list.component.css'
})
export class PublisherList implements OnInit {
  private publisherService = inject(PublisherService);
  private toast = inject(ToastService);

  publishers = signal<Publisher[]>([]);
  loading = signal<boolean>(true);
  searchTerm = signal<string>('');

  filteredPublishers = computed(() => {
    const query = this.searchTerm().trim().toLowerCase();
    const list = this.publishers();
    if (!query) return list;
    return list.filter(p =>
      p.name.toLowerCase().includes(query) ||
      (p.address && p.address.toLowerCase().includes(query)) ||
      (p.phone && p.phone.toLowerCase().includes(query))
    );
  });

  ngOnInit(): void {
    this.loadPublishers();
  }

  loadPublishers(): void {
    this.loading.set(true);
    this.publisherService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.publishers.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('فشل تحميل قائمة دور النشر');
        this.loading.set(false);
      }
    });
  }

  deletePublisher(pub: Publisher): void {
    if (confirm(`هل أنت متأكد من حذف دار النشر "${pub.name}"؟`)) {
      this.publisherService.delete(pub.publisherId).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم حذف دار النشر بنجاح');
            this.publishers.update(list => list.filter(p => p.publisherId !== pub.publisherId));
          } else {
            this.toast.error(res.message || 'فشل حذف دار النشر');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الحذف')
      });
    }
  }
}
