import { CommonModule, formatDate } from '@angular/common';
import { Component, Inject } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { finalize } from 'rxjs/operators';
import { Book, CreateBookRequest, UpdateBookRequest } from '../../../core/models/book.model';
import { BooksApiService } from '../../../core/services/books-api.service';

interface BookFormDialogData {
  mode: 'add' | 'edit';
  book?: Book;
}

@Component({
  selector: 'app-book-form-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatSnackBarModule
  ],
  templateUrl: './book-form-dialog.component.html',
  styleUrl: './book-form-dialog.component.scss'
})
export class BookFormDialogComponent {
  readonly isEditMode = this.data.mode === 'edit';
  isSaving = false;
  errorMessage = '';

  readonly form = this.formBuilder.group({
    title: [
      this.data.book?.title ?? '',
      [Validators.required, Validators.maxLength(200)]
    ],
    author: [
      this.data.book?.author ?? '',
      [Validators.required, Validators.maxLength(120)]
    ],
    isbn: [
      this.data.book?.isbn ?? '',
      [Validators.required, Validators.pattern(/^[0-9-]+$/), this.isbnLengthValidator]
    ],
    publicationDate: [
      this.data.book ? this.parseDate(this.data.book.publicationDate) : null,
      [Validators.required]
    ]
  });

  constructor(
    @Inject(MAT_DIALOG_DATA) public readonly data: BookFormDialogData,
    private readonly dialogRef: MatDialogRef<BookFormDialogComponent, Book>,
    private readonly formBuilder: FormBuilder,
    private readonly booksApiService: BooksApiService,
    private readonly snackBar: MatSnackBar
  ) {}

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const publicationDate = this.toIsoDate(raw.publicationDate as Date);
    const payload: CreateBookRequest | UpdateBookRequest = {
      title: raw.title!.trim(),
      author: raw.author!.trim(),
      isbn: raw.isbn!.trim(),
      publicationDate
    };

    this.isSaving = true;
    this.errorMessage = '';

    const request$ = this.isEditMode
      ? this.booksApiService.updateBook(this.data.book!.id, payload as UpdateBookRequest)
      : this.booksApiService.createBook(payload as CreateBookRequest);

    request$
      .pipe(finalize(() => (this.isSaving = false)))
      .subscribe({
        next: (book) => {
          this.snackBar.open(
            this.isEditMode ? 'Book updated successfully.' : 'Book created successfully.',
            'Close',
            { duration: 3000 }
          );
          this.dialogRef.close(book);
        },
        error: (error) => {
          this.errorMessage = this.booksApiService.toUserMessage(error);
        }
      });
  }

  cancel(): void {
    if (!this.isSaving) {
      this.dialogRef.close();
    }
  }

  private isbnLengthValidator(control: AbstractControl): ValidationErrors | null {
    const value = String(control.value ?? '');
    const normalized = value.replaceAll('-', '');

    if (normalized.length < 10 || normalized.length > 13) {
      return { isbnLength: true };
    }

    return null;
  }

  private parseDate(value: string): Date {
    const [year, month, day] = value.split('-').map((part) => Number(part));
    return new Date(year, month - 1, day);
  }

  private toIsoDate(date: Date): string {
    return formatDate(date, 'yyyy-MM-dd', 'en-US');
  }
}
