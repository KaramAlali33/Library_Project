import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BorrowingRuleService } from '../../../core/services/borrowing-rule.service';
import { ToastService } from '../../../core/services/toast.service';
import { BorrowingRule } from '../../../models/borrowing-rule.model';

@Component({
  selector: 'app-borrowing-rule-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './borrowing-rule-list.component.html',
  styleUrl: './borrowing-rule-list.component.css'
})
export class BorrowingRuleList implements OnInit {
  private ruleService = inject(BorrowingRuleService);
  private toast = inject(ToastService);

  rules = signal<BorrowingRule[]>([]);
  loading = signal<boolean>(true);

  ngOnInit(): void {
    this.loadRules();
  }

  loadRules(): void {
    this.loading.set(true);
    this.ruleService.getAll().subscribe({
      next: res => {
        if (res.success && res.data) {
          this.rules.set(res.data);
        }
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('فشل تحميل قواعد الإعارة');
        this.loading.set(false);
      }
    });
  }

  deleteRule(rule: BorrowingRule): void {
    if (confirm(`هل أنت متأكد من حذف القاعدة "${rule.ruleName}"؟`)) {
      this.ruleService.delete(rule.ruleId).subscribe({
        next: res => {
          if (res.success) {
            this.toast.success('تم حذف القاعدة بنجاح');
            this.rules.update(list => list.filter(r => r.ruleId !== rule.ruleId));
          } else {
            this.toast.error(res.message || 'فشل حذف القاعدة');
          }
        },
        error: () => this.toast.error('حدث خطأ أثناء الحذف')
      });
    }
  }
}
