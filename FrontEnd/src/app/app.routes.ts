import { Routes } from '@angular/router';
import { adminGuard } from './core/guards/admin.guard';
import { memberGuard } from './core/guards/member.guard';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  // ─── Public Layout & Routes ──────────────────────────────────────────────
  {
    path: '',
    loadComponent: () => import('./shared/layout/public-layout/public-layout.component').then(m => m.PublicLayoutComponent),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./features/home/home.component').then(m => m.HomeComponent)
      },
      {
        path: 'books',
        loadComponent: () => import('./features/books/book-list/book-list.component').then(m => m.BookList)
      },
      {
        path: 'books/:id',
        loadComponent: () => import('./features/books/book-detail/book-detail.component').then(m => m.BookDetail)
      },
      {
        path: 'login',
        canActivate: [authGuard],
        loadComponent: () => import('./features/auth/login/login.component').then(m => m.Login)
      },
      {
        path: 'register',
        canActivate: [authGuard],
        loadComponent: () => import('./features/auth/register/register.component').then(m => m.Register)
      }
    ]
  },

  // ─── Admin Layout (Sidebar + Navbar) ────────────────────────────────────
  {
    path: 'admin',
    canActivate: [adminGuard],
    loadComponent: () => import('./shared/layout/admin-layout/admin-layout.component').then(m => m.AdminLayout),
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard',       loadComponent: () => import('./features/dashboard/dashboard/dashboard.component').then(m => m.Dashboard) },

      // Books
      { path: 'books',           loadComponent: () => import('./features/books/book-list/book-list.component').then(m => m.BookList) },
      { path: 'books/new',       loadComponent: () => import('./features/books/book-form/book-form.component').then(m => m.BookForm) },
      { path: 'books/:id',       loadComponent: () => import('./features/books/book-detail/book-detail.component').then(m => m.BookDetail) },
      { path: 'books/:id/edit',  loadComponent: () => import('./features/books/book-form/book-form.component').then(m => m.BookForm) },

      // Members
      { path: 'members',         loadComponent: () => import('./features/members/member-list/member-list.component').then(m => m.MemberList) },
      { path: 'members/new',     loadComponent: () => import('./features/members/member-form/member-form.component').then(m => m.MemberForm) },
      { path: 'members/:id',     loadComponent: () => import('./features/members/member-detail/member-detail.component').then(m => m.MemberDetail) },
      { path: 'members/:id/edit',loadComponent: () => import('./features/members/member-form/member-form.component').then(m => m.MemberForm) },

      // Borrowings
      { path: 'borrowings',      loadComponent: () => import('./features/borrowings/borrowing-list/borrowing-list.component').then(m => m.BorrowingList) },
      { path: 'borrowings/new',  loadComponent: () => import('./features/borrowings/borrowing-form/borrowing-form.component').then(m => m.BorrowingForm) },

      // Authors
      { path: 'authors',         loadComponent: () => import('./features/authors/author-list/author-list.component').then(m => m.AuthorList) },
      { path: 'authors/new',     loadComponent: () => import('./features/authors/author-form/author-form.component').then(m => m.AuthorForm) },
      { path: 'authors/:id/edit',loadComponent: () => import('./features/authors/author-form/author-form.component').then(m => m.AuthorForm) },

      // Publishers
      { path: 'publishers',         loadComponent: () => import('./features/publishers/publisher-list/publisher-list.component').then(m => m.PublisherList) },
      { path: 'publishers/new',     loadComponent: () => import('./features/publishers/publisher-form/publisher-form.component').then(m => m.PublisherForm) },
      { path: 'publishers/:id/edit',loadComponent: () => import('./features/publishers/publisher-form/publisher-form.component').then(m => m.PublisherForm) },

      // Categories
      { path: 'categories',         loadComponent: () => import('./features/categories/category-list/category-list.component').then(m => m.CategoryList) },
      { path: 'categories/new',     loadComponent: () => import('./features/categories/category-form/category-form.component').then(m => m.CategoryForm) },
      { path: 'categories/:id/edit',loadComponent: () => import('./features/categories/category-form/category-form.component').then(m => m.CategoryForm) },

      // Borrowing Rules
      { path: 'borrowing-rules',         loadComponent: () => import('./features/borrowing-rules/borrowing-rule-list/borrowing-rule-list.component').then(m => m.BorrowingRuleList) },
      { path: 'borrowing-rules/new',     loadComponent: () => import('./features/borrowing-rules/borrowing-rule-form/borrowing-rule-form.component').then(m => m.BorrowingRuleForm) },
      { path: 'borrowing-rules/:id/edit',loadComponent: () => import('./features/borrowing-rules/borrowing-rule-form/borrowing-rule-form.component').then(m => m.BorrowingRuleForm) },

      // User Accounts
      { path: 'users',           loadComponent: () => import('./features/admin/user-list/user-list.component').then(m => m.UserList) },
      { path: 'users/new',       loadComponent: () => import('./features/admin/user-form/user-form.component').then(m => m.UserForm) },
      { path: 'users/:id/edit',  loadComponent: () => import('./features/admin/user-form/user-form.component').then(m => m.UserForm) },
    ]
  },

  // ─── Member Portal ───────────────────────────────────────────────────────
  {
    path: 'portal',
    canActivate: [memberGuard],
    loadComponent: () => import('./shared/layout/member-layout/member-layout.component').then(m => m.MemberLayout),
    children: [
      { path: '', redirectTo: 'books', pathMatch: 'full' },
      { path: 'books',          loadComponent: () => import('./features/books/book-list/book-list.component').then(m => m.BookList) },
      { path: 'books/:id',      loadComponent: () => import('./features/books/book-detail/book-detail.component').then(m => m.BookDetail) },
      { path: 'my-borrowings',  loadComponent: () => import('./features/borrowings/my-borrowings/my-borrowings.component').then(m => m.MyBorrowings) },
    ]
  },

  // ─── 404 & Not Found ─────────────────────────────────────────────────────
  {
    path: 'not-found',
    loadComponent: () => import('./features/not-found/not-found.component').then(m => m.NotFoundComponent)
  },
  {
    path: '**',
    loadComponent: () => import('./features/not-found/not-found.component').then(m => m.NotFoundComponent)
  }
];
