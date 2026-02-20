import { Routes } from '@angular/router';
import { BooksPageComponent } from './features/books/books-page.component';

export const routes: Routes = [
  {
    path: '',
    component: BooksPageComponent
  },
  {
    path: '**',
    redirectTo: ''
  }
];
