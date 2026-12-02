import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MemberService } from '../../../core/services/member.service';
import { ToastService } from '../../../core/services/toast.service';
import { Member } from '../../../models/member.model';

@Component({
  selector: 'app-member-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './member-list.component.html',
  styleUrl: './member-list.component.css'
})
export class MemberList implements OnInit {
  private memberService = inject(MemberService);
  private toast = inject(ToastService);

  members = signal<Member[]>([]);
  loading = signal<boolean>(true);
  searchTerm = signal<string>('');

  filteredMembers = computed(() => {
    const query = this.searchTerm().trim().toLowerCase();
    const list = this.members();
    if (!query) return list;
    return list.filter(m =>
      m.fullName.toLowerCase().includes(query) ||
      m.email.toLowerCase().includes(query) ||
      (m.phone && m.phone.toLowerCase().includes(query)) ||
      (m.address && m.address.toLowerCase().includes(query))
    );
  });

  ngOnInit(): void {
    this.loadMembers();
  }

  loadMembers(): void {
    this.loading.set(true);
    this.memberService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.members.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('فشل تحميل قائمة الأعضاء');
        this.loading.set(false);
      }
    });
  }

  deleteMember(m: Member): void {
    if (confirm(`هل أنت متأكد من حذف حساب العضو "${m.fullName}"؟`)) {
      this.memberService.delete(m.memberId).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم حذف العضو بنجاح');
            this.members.update(list => list.filter(x => x.memberId !== m.memberId));
          } else {
            this.toast.error(res.message || 'فشل حذف العضو');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الحذف')
      });
    }
  }
}
