import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { NotificationService } from './notification';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notifications = inject(NotificationService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      notifications.error(getErrorMessage(error));
      return throwError(() => error);
    }),
  );
};

function getErrorMessage(error: HttpErrorResponse): string {
  if (error.status === 0) {
    return 'Cannot reach the ServiceWorkerRegistration. Is the API running?';
  }

  const problem = error.error; // ProblemDetails sent by the API

  //Validation errors look like: { errors: {Name : ["Name is required"] } }
  if (problem?.errors) {
    const messages: string[] = [];
    for (const field in problem.errors) {
      messages.push(...problem.errors[field]);
    }
    return messages.join(' ');
  }

  // Other API errors (404, 409, 500): prefer the detail, fall back to the title
  return problem?.detail ?? problem?.title ?? 'Something went wrong';
}
