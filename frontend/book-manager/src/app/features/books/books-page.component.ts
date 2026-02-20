import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatToolbarModule } from '@angular/material/toolbar';
import { finalize } from 'rxjs/operators';
import { Book } from '../../core/models/book.model';
import { BooksApiService } from '../../core/services/books-api.service';
import { BookFormDialogComponent } from './dialogs/book-form-dialog.component';
import { ConfirmDeleteDialogComponent } from './dialogs/confirm-delete-dialog.component';

@Component({
  selector: 'app-books-page',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatProgressBarModule,
    MatDialogModule,
    MatSnackBarModule
  ],
  templateUrl: './books-page.component.html',
  styleUrl: './books-page.component.scss'
})
export class BooksPageComponent implements OnInit, AfterViewInit {
  readonly displayedColumns = ['title', 'author', 'isbn', 'publicationDate', 'actions'];
  readonly filterControl = new FormControl('', { nonNullable: true });
  readonly dataSource = new MatTableDataSource<Book>([]);

  isLoading = true;
  errorMessage = '';
  deletingBookId: number | null = null;

  @ViewChild(MatSort) sort!: MatSort;
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor(
    private readonly booksApiService: BooksApiService,
    private readonly dialog: MatDialog,
    private readonly snackBar: MatSnackBar
  ) {
    this.dataSource.filterPredicate = (book, filter) => {
      const lookup = `${book.title} ${book.author} ${book.isbn} ${book.publicationDate}`.toLowerCase();
      return lookup.includes(filter.trim().toLowerCase());
    };
  }

  ngOnInit(): void {
    this.filterControl.valueChanges.subscribe((value) => {
      this.dataSource.filter = value;
      if (this.paginator) {
        this.paginator.firstPage();
      }
    });

    this.loadBooks();
  }

  ngAfterViewInit(): void {
    this.dataSource.sort = this.sort;
    this.dataSource.paginator = this.paginator;
    this.dataSource.sortingDataAccessor = (book, property) => {
      if (property === 'publicationDate') {
        return book.publicationDate;
      }

      return String((book as unknown as Record<string, unknown>)[property] ?? '');
    };
  }

  loadBooks(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.booksApiService
      .getBooks()
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (books) => {
          this.dataSource.data = books;
        },
        error: (error) => {
          this.errorMessage = this.booksApiService.toUserMessage(error);
        }
      });
  }

  openAddDialog(): void {
    const dialogRef = this.dialog.open(BookFormDialogComponent, {
      width: '560px',
      maxWidth: '95vw',
      disableClose: true,
      data: { mode: 'add' as const }
    });

    dialogRef.afterClosed().subscribe((createdBook?: Book) => {
      if (createdBook) {
        this.dataSource.data = [...this.dataSource.data, createdBook].sort((a, b) => a.id - b.id);
      }
    });
  }

  openEditDialog(book: Book): void {
    const dialogRef = this.dialog.open(BookFormDialogComponent, {
      width: '560px',
      maxWidth: '95vw',
      disableClose: true,
      data: { mode: 'edit' as const, book }
    });

    dialogRef.afterClosed().subscribe((updatedBook?: Book) => {
      if (updatedBook) {
        this.dataSource.data = this.dataSource.data.map((item) =>
          item.id === updatedBook.id ? updatedBook : item
        );
      }
    });
  }

  confirmDelete(book: Book): void {
    const dialogRef = this.dialog.open(ConfirmDeleteDialogComponent, {
      width: '420px',
      maxWidth: '95vw'
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.deleteBook(book);
      }
    });
  }

  private deleteBook(book: Book): void {
    this.deletingBookId = book.id;

    this.booksApiService
      .deleteBook(book.id)
      .pipe(finalize(() => (this.deletingBookId = null)))
      .subscribe({
        next: () => {
          this.dataSource.data = this.dataSource.data.filter((item) => item.id !== book.id);
          this.snackBar.open('Book deleted successfully.', 'Close', { duration: 3000 });
        },
        error: (error) => {
          this.snackBar.open(this.booksApiService.toUserMessage(error), 'Close', { duration: 4500 });
        }
      });
  }
}
