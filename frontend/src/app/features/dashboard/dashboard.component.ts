import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { Router } from '@angular/router';
import { LeaveService } from '../../core/services/leave.service';

interface DashboardStats {
  pendingLeaveRequests: number;
  upcomingLeaves: number;
  unreadNotifications: number;
  documentsToSign: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    MatChipsModule
  ],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  private leaveService = inject(LeaveService);
  private router = inject(Router);

  stats = signal<DashboardStats>({
    pendingLeaveRequests: 0,
    upcomingLeaves: 0,
    unreadNotifications: 0,
    documentsToSign: 0
  });

  recentLeaveRequests = signal<any[]>([]);
  isLoading = signal(true);

  displayedColumns = ['leaveType', 'startDate', 'endDate', 'status'];

  async ngOnInit(): Promise<void> {
    await this.loadDashboardData();
  }

  async loadDashboardData(): Promise<void> {
    this.isLoading.set(true);

    try {
      // Load recent leave requests
      const leaves = await this.leaveService.getLeaveRequests({ take: 5 });
      this.recentLeaveRequests.set(leaves);

      // Calculate stats
      const pendingCount = leaves.filter(l => l.status === 'Pending').length;
      
      this.stats.set({
        pendingLeaveRequests: pendingCount,
        upcomingLeaves: 2,
        unreadNotifications: 5,
        documentsToSign: 1
      });
    } catch (error) {
      console.error('Error loading dashboard data:', error);
    } finally {
      this.isLoading.set(false);
    }
  }

  navigateToLeaveRequests(): void {
    this.router.navigate(['/leaves']);
  }

  navigateToChatbot(): void {
    this.router.navigate(['/chatbot']);
  }

  getStatusColor(status: string): string {
    switch (status) {
      case 'Approved':
        return 'primary';
      case 'Rejected':
        return 'warn';
      default:
        return 'accent';
    }
  }
}
