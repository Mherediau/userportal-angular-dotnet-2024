import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { LeaveService } from './leave.service';
import { LeaveRequest } from './models/leave-request.model';

@Component({
  selector: 'app-leave-request',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatButtonModule,
    MatSnackBarModule,
  ],
  template: `
    <div class="container">
      <mat-card>
        <mat-card-header>
          <mat-card-title>Request Leave</mat-card-title>
          <mat-card-subtitle>Submit a new leave request</mat-card-subtitle>
        </mat-card-header>

        <mat-card-content>
          <form [formGroup]="leaveForm" (ngSubmit)="onSubmit()">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Leave Type</mat-label>
              <mat-select formControlName="leaveType" required>
                <mat-option value="Annual">Annual Leave</mat-option>
                <mat-option value="Sick">Sick Leave</mat-option>
                <mat-option value="Personal">Personal Leave</mat-option>
                <mat-option value="Unpaid">Unpaid Leave</mat-option>
              </mat-select>
              @if (leaveForm.get('leaveType')?.hasError('required') && leaveForm.get('leaveType')?.touched) {
                <mat-error>Leave type is required</mat-error>
              }
            </mat-form-field>

            <div class="date-range">
              <mat-form-field appearance="outline">
                <mat-label>Start Date</mat-label>
                <input 
                  matInput 
                  [matDatepicker]="startPicker"
                  formControlName="startDate"
                  [min]="minDate"
                  required
                />
                <mat-datepicker-toggle matIconSuffix [for]="startPicker"></mat-datepicker-toggle>
                <mat-datepicker #startPicker></mat-datepicker>
                @if (leaveForm.get('startDate')?.hasError('required') && leaveForm.get('startDate')?.touched) {
                  <mat-error>Start date is required</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline">
                <mat-label>End Date</mat-label>
                <input 
                  matInput 
                  [matDatepicker]="endPicker"
                  formControlName="endDate"
                  [min]="leaveForm.get('startDate')?.value"
                  required
                />
                <mat-datepicker-toggle matIconSuffix [for]="endPicker"></mat-datepicker-toggle>
                <mat-datepicker #endPicker></mat-datepicker>
                @if (leaveForm.get('endDate')?.hasError('required') && leaveForm.get('endDate')?.touched) {
                  <mat-error>End date is required</mat-error>
                }
              </mat-form-field>
            </div>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Reason</mat-label>
              <textarea 
                matInput 
                formControlName="reason"
                rows="4"
                placeholder="Please provide a reason for your leave request"
                required
              ></textarea>
              @if (leaveForm.get('reason')?.hasError('required') && leaveForm.get('reason')?.touched) {
                <mat-error>Reason is required</mat-error>
              }
              @if (leaveForm.get('reason')?.hasError('minlength')) {
                <mat-error>Reason must be at least 10 characters</mat-error>
              }
            </mat-form-field>

            <div class="balance-info">
              <p><strong>Available Balance:</strong></p>
              <ul>
                <li>Annual: {{ balance().annual }} days</li>
                <li>Sick: {{ balance().sick }} days</li>
                <li>Personal: {{ balance().personal }} days</li>
              </ul>
            </div>
          </form>
        </mat-card-content>

        <mat-card-actions align="end">
          <button mat-button type="button" (click)="onCancel()">Cancel</button>
          <button 
            mat-raised-button 
            color="primary" 
            [disabled]="!leaveForm.valid || isSubmitting()"
            (click)="onSubmit()"
          >
            @if (isSubmitting()) {
              <span>Submitting...</span>
            } @else {
              <span>Submit Request</span>
            }
          </button>
        </mat-card-actions>
      </mat-card>
    </div>
  `,
  styles: [`
    .container {
      max-width: 800px;
      margin: 2rem auto;
      padding: 1rem;
    }

    mat-card {
      margin-bottom: 2rem;
    }

    .full-width {
      width: 100%;
      margin-bottom: 1rem;
    }

    .date-range {
      display: flex;
      gap: 1rem;
      margin-bottom: 1rem;

      mat-form-field {
        flex: 1;
      }
    }

    .balance-info {
      background-color: #f5f5f5;
      padding: 1rem;
      border-radius: 4px;
      margin-top: 1rem;

      p {
        margin: 0 0 0.5rem 0;
      }

      ul {
        margin: 0;
        padding-left: 1.5rem;
      }
    }

    mat-card-actions {
      padding: 16px;
    }
  `]
})
export class LeaveRequestComponent implements OnInit {
  private fb = inject(FormBuilder);
  private leaveService = inject(LeaveService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  leaveForm!: FormGroup;
  minDate = new Date();
  isSubmitting = signal(false);
  balance = signal({
    annual: 20,
    sick: 10,
    personal: 5
  });

  ngOnInit(): void {
    this.leaveForm = this.fb.group({
      leaveType: ['', Validators.required],
      startDate: ['', Validators.required],
      endDate: ['', Validators.required],
      reason: ['', [Validators.required, Validators.minLength(10)]],
    });

    this.loadLeaveBalance();
  }

  loadLeaveBalance(): void {
    this.leaveService.getLeaveBalance().subscribe({
      next: (balance) => {
        this.balance.set(balance);
      },
      error: (error) => {
        console.error('Error loading leave balance:', error);
      }
    });
  }

  onSubmit(): void {
    if (this.leaveForm.valid && !this.isSubmitting()) {
      this.isSubmitting.set(true);

      const leaveRequest: LeaveRequest = {
        leaveType: this.leaveForm.value.leaveType,
        startDate: this.leaveForm.value.startDate,
        endDate: this.leaveForm.value.endDate,
        reason: this.leaveForm.value.reason,
      };

      this.leaveService.createLeaveRequest(leaveRequest).subscribe({
        next: () => {
          this.snackBar.open('Leave request submitted successfully!', 'Close', {
            duration: 3000,
            horizontalPosition: 'end',
            verticalPosition: 'top',
          });
          this.router.navigate(['/leave/history']);
        },
        error: (error) => {
          this.isSubmitting.set(false);
          this.snackBar.open(
            'Error submitting leave request. Please try again.',
            'Close',
            {
              duration: 5000,
              horizontalPosition: 'end',
              verticalPosition: 'top',
            }
          );
          console.error('Error submitting leave request:', error);
        },
      });
    }
  }

  onCancel(): void {
    this.router.navigate(['/leave/history']);
  }
}
