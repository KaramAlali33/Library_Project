import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css'
})
export class Sidebar {
  auth = inject(AuthService);

  navItems: NavItem[] = [
    { label: 'لوحة التحكم',   icon: 'bi-speedometer2',      route: '/admin/dashboard'       },
    { label: 'الكتب',         icon: 'bi-book',              route: '/admin/books'            },
    { label: 'الاستعارات',    icon: 'bi-arrow-left-right',  route: '/admin/borrowings'       },
    { label: 'الأعضاء',       icon: 'bi-people',            route: '/admin/members'          },
    { label: 'المؤلفون',      icon: 'bi-pen',               route: '/admin/authors'          },
    { label: 'دور النشر',     icon: 'bi-building',          route: '/admin/publishers'       },
    { label: 'التصنيفات',     icon: 'bi-tags',              route: '/admin/categories'       },
    { label: 'قواعد الإعارة', icon: 'bi-sliders',           route: '/admin/borrowing-rules'  },
    { label: 'المستخدمون',    icon: 'bi-shield-lock',       route: '/admin/users'            },
  ];
}
