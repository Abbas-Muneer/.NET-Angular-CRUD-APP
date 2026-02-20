import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { Book, CreateBookRequest, UpdateBookRequest } from '../models/book.model';

@Injectable({
  providedIn: 'root'
})
export class BooksApiService {
  private readonly baseUrl = `${environment.apiBaseUrl}/api/books`;

  constructor(private readonly http: HttpClient) {}

  getBooks(): Observable<Book[]> {
    return this.http
      .get<Book[]>(this.baseUrl)
      .pipe(catchError((error) => this.handleError(error)));
  }

  createBook(payload: CreateBookRequest): Observable<Book> {
    return this.http
      .post<Book>(this.baseUrl, payload)
      .pipe(catchError((error) => this.handleError(error)));
  }

  updateBook(id: number, payload: UpdateBookRequest): Observable<Book> {
    return this.http
      .put<Book>(`${this.baseUrl}/${id}`, payload)
      .pipe(catchError((error) => this.handleError(error)));
  }

  deleteBook(id: number): Observable<void> {
    return this.http
      .delete<void>(`${this.baseUrl}/${id}`)
      .pipe(catchError((error) => this.handleError(error)));
  }

  toUserMessage(error: unknown): string {
    if (!(error instanceof HttpErrorResponse)) {
      return 'Something went wrong. Please try again.';
    }

    if (error.status === 0) {
      return 'Cannot reach the API. Check backend server and CORS settings.';
    }

    const validationErrors = this.extractValidationMessages(error);

    if (validationErrors.length > 0) {
      return validationErrors.join(' ');
    }

    if (typeof error.error?.detail === 'string') {
      return error.error.detail;
    }

    if (typeof error.error?.title === 'string') {
      return error.error.title;
    }

    return `Request failed with status ${error.status}.`;
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    return throwError(() => error);
  }

  private extractValidationMessages(error: HttpErrorResponse): string[] {
    const errors = error.error?.errors;

    if (!errors || typeof errors !== 'object') {
      return [];
    }

    return Object.values(errors)
      .flatMap((messages) => (Array.isArray(messages) ? messages : []))
      .filter((message): message is string => typeof message === 'string');
  }
}
