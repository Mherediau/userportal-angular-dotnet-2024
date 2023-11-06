import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full'
  },
  {
    path: 'dashboard',
    loadComponent: () => 
      import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'leaves',
    loadComponent: () => 
      import('./features/leave/leave-request.component').then(m => m.LeaveRequestComponent)
  },
  {
    path: 'chatbot',
    loadComponent: () => 
      import('./features/chatbot/chatbot.component').then(m => m.ChatbotComponent)
  },
  {
    path: '**',
    redirectTo: '/dashboard'
  }
];
