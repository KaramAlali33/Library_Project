import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { UserService } from '../../../core/services/user.service';
import { ToastService } from '../../../core/services/toast.service';
import { UserAccount } from '../../../models/user.model';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './user-list.component.html',
  styleUrl: './user-list.component.css'
})
export class UserList implements OnInit {
  private userService = inject(UserService);
  private toast = inject(ToastService);

  users = signal<UserAccount[]>([]);
  loading = signal<boolean>(true);
  searchTerm = signal<string>('');

  filteredUsers = computed(() => {
    const query = this.searchTerm().trim().toLowerCase();
    const list = this.users();
    if (!query) return list;
    return list.filter(u =>
      u.username.toLowerCase().includes(query) ||
      (u.roleName && u.roleName.toLowerCase().includes(query)) ||
      (u.memberName && u.memberName.toLowerCase().includes(query))
    );
  });

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading.set(true);
    this.userService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.users.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('فشل تحميل قائمة المستخدمين');
        this.loading.set(false);
      }
    });
  }

  deleteUser(u: UserAccount): void {
    if (confirm(`هل أنت متأكد من حذف حساب المستخدم "${u.username}"؟`)) {
      this.userService.delete(u.loginId).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم حذف الحساب بنجاح');
            this.users.update(list => list.filter(x => x.loginId !== u.loginId));
          } else {
            this.toast.error(res.message || 'فشل حذف الحساب');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الحذف')
      });
    }
  }
}
