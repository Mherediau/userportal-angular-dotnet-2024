# Enterprise User Portal - Angular + .NET Core (2024)

## 🎯 Project Overview

Modern enterprise self-service portal with Angular 17 standalone components and .NET Core 8 microservices. Features SSO, multi-factor authentication, AI-powered chatbot, workflow automation, and document management.

## 🏗️ Architecture

```
Frontend (Angular 17 Standalone)
    ↓ HTTPS
Azure API Management Gateway
    ↓
.NET Core 8 Microservices
    ↓
SQL Server 2022 + Azure Blob Storage + Redis + Service Bus
```

## 📁 Project Structure

```
UserPortal_AngularDotNet_2024_Implementation/
├── frontend/                          # Angular 17 SPA
│   ├── src/
│   │   ├── app/
│   │   │   ├── features/
│   │   │   │   ├── leave/
│   │   │   │   │   ├── leave-request.component.ts
│   │   │   │   │   ├── leave-history.component.ts
│   │   │   │   │   └── leave.service.ts
│   │   │   │   ├── documents/
│   │   │   │   │   ├── document-list.component.ts
│   │   │   │   │   ├── document-upload.component.ts
│   │   │   │   │   └── document.service.ts
│   │   │   │   ├── workflow/
│   │   │   │   │   └── approval-list.component.ts
│   │   │   │   └── dashboard/
│   │   │   │       └── dashboard.component.ts
│   │   │   ├── core/
│   │   │   │   ├── services/
│   │   │   │   │   ├── auth.service.ts
│   │   │   │   │   └── notification.service.ts
│   │   │   │   └── interceptors/
│   │   │   │       └── auth.interceptor.ts
│   │   │   ├── shared/
│   │   │   │   └── components/
│   │   │   │       ├── navbar.component.ts
│   │   │   │       └── chatbot.component.ts
│   │   │   ├── app.component.ts
│   │   │   ├── app.config.ts
│   │   │   └── app.routes.ts
│   │   └── main.ts
│   ├── angular.json
│   ├── package.json
│   └── tsconfig.json
│
├── backend/                           # .NET Core 8 Microservices
│   ├── UserPortal.Api/
│   │   ├── Controllers/
│   │   │   ├── UsersController.cs
│   │   │   ├── LeavesController.cs
│   │   │   ├── DocumentsController.cs
│   │   │   ├── WorkflowsController.cs
│   │   │   └── ChatbotController.cs
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── UserPortal.Core/
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── LeaveRequest.cs
│   │   │   ├── Document.cs
│   │   │   └── WorkflowInstance.cs
│   │   ├── Interfaces/
│   │   │   └── ILeaveService.cs
│   │   └── DTOs/
│   ├── UserPortal.Infrastructure/
│   │   ├── Data/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   └── Repositories/
│   │   ├── Services/
│   │   │   ├── LeaveService.cs
│   │   │   ├── DocumentService.cs
│   │   │   ├── WorkflowService.cs
│   │   │   └── AIChatbotService.cs
│   │   └── Azure/
│   │       ├── BlobStorageService.cs
│   │       └── ServiceBusService.cs
│   └── UserPortal.sln
│
├── docker-compose.yml
├── azure-pipelines.yml
└── README.md
```

## 🚀 Technology Stack

### Frontend

- **Angular**: 17.0.0 (Standalone Components)
- **TypeScript**: 5.2.2
- **NgRx**: 17.0.0 (State Management)
- **Angular Material**: 17.0.0
- **RxJS**: 7.8.1
- **Signals API**: Built-in Angular 17
- **Chart.js**: 4.4.0

### Backend

- **C#**: 12 (.NET 8)
- **ASP.NET Core**: 8.0
- **Entity Framework Core**: 8.0
- **SQL Server**: 2022
- **Redis**: 7.2 (Distributed Cache)
- **Azure Service Bus**: Latest (Messaging)
- **Azure Blob Storage**: Latest (Documents)
- **Azure OpenAI**: GPT-4 (Chatbot)
- **IdentityServer**: 6.3 (OAuth2/OIDC)
- **MediatR**: 12.2.0 (CQRS)
- **FluentValidation**: 11.9.0

## 🔧 Setup Instructions

### Prerequisites

- Node.js 20+
- .NET 8 SDK
- Docker & Docker Compose
- Azure CLI (for cloud deployment)
- SQL Server 2022 or Azure SQL

### 1. Clone and Setup Frontend

```bash
cd frontend
npm install
ng serve
```

Frontend runs on: http://localhost:4200

### 2. Setup Backend

```bash
cd backend
dotnet restore
dotnet ef database update --project UserPortal.Infrastructure
dotnet run --project UserPortal.Api
```

Backend API: https://localhost:7001
Swagger: https://localhost:7001/swagger

### 3. Using Docker Compose (Recommended)

```bash
docker-compose up -d
```

Services:

- Frontend: http://localhost:4200
- Backend API: https://localhost:7001
- SQL Server: localhost:1433
- Redis: localhost:6379
- Seq (Logging): http://localhost:5341

## 📊 Key Features

### 1. Authentication & Authorization

- Azure AD SSO integration
- Multi-factor authentication (TOTP, SMS)
- JWT token-based authentication
- Role-based access control (RBAC)
- Password reset and account recovery

### 2. Self-Service Portal

- **HR Services**: Leave requests, timesheet, payslips, benefits
- **IT Services**: Software/hardware requests, VPN access
- **Finance**: Expense reimbursement, invoice approvals
- **Facilities**: Room booking, parking, maintenance

### 3. Document Management

- Secure upload/download with virus scanning
- Version control and audit trail
- Full-text search (Azure Cognitive Search)
- Document approval workflows
- Retention policies

### 4. Workflow Engine

- Configurable multi-stage approvals
- Email and in-app notifications
- Workflow designer (drag-and-drop)
- Approval delegation
- SLA tracking

### 5. AI-Powered Chatbot

- Natural language understanding (GPT-4)
- Context-aware responses
- HR policy queries
- IT support automation
- Ticket creation from chat
- Multilingual support (10+ languages)

### 6. Real-Time Notifications

- SignalR for real-time updates
- Push notifications
- Email digests
- SMS alerts for critical items
- Customizable preferences

## 🔐 Environment Variables

### Frontend (environment.ts)

```typescript
export const environment = {
  production: false,
  apiUrl: "https://localhost:7001/api",
  azureAdClientId: "your-azure-ad-client-id",
  azureAdTenantId: "your-tenant-id",
  signalRUrl: "https://localhost:7001/hubs",
};
```

### Backend (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=UserPortal;Trusted_Connection=True;",
    "Redis": "localhost:6379"
  },
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id"
  },
  "AzureStorage": {
    "ConnectionString": "your-azure-storage-connection",
    "ContainerName": "documents"
  },
  "AzureServiceBus": {
    "ConnectionString": "your-service-bus-connection"
  },
  "AzureOpenAI": {
    "Endpoint": "https://your-instance.openai.azure.com/",
    "ApiKey": "your-api-key",
    "DeploymentName": "gpt-4"
  }
}
```

## 🧪 Testing

### Frontend Tests

```bash
cd frontend
ng test
ng e2e
```

### Backend Tests

```bash
cd backend
dotnet test
dotnet test --collect:"XPlat Code Coverage"
```

## 📈 Performance Optimizations

1. **Frontend**:

   - Angular Signals for reactivity
   - Lazy loading with standalone components
   - OnPush change detection
   - Service workers for PWA
   - Image optimization with NgOptimizedImage

2. **Backend**:

   - Distributed caching with Redis
   - Response compression
   - Database query optimization
   - Async/await patterns
   - Output caching (.NET 8 feature)

3. **Azure Services**:
   - CDN for static assets
   - Application Gateway with WAF
   - Auto-scaling based on metrics
   - Azure Front Door for global load balancing

## 🔄 CI/CD Pipeline

### Azure DevOps Pipeline

```yaml
# Frontend
- Angular build with optimization
- Run unit tests (Jasmine/Karma)
- Run E2E tests (Playwright)
- Build Docker image
- Push to Azure Container Registry
- Deploy to Azure Static Web Apps

# Backend
- .NET restore and build
- Run unit tests (xUnit)
- Run integration tests
- Code coverage analysis
- Build Docker image
- Push to ACR
- Deploy to Azure Kubernetes Service
```

## 📦 Deployment

### Development

```bash
docker-compose up -d
```

### Azure Production

```bash
# Login to Azure
az login

# Deploy infrastructure
az deployment group create \
  --resource-group user-portal-rg \
  --template-file infrastructure/main.bicep

# Deploy applications
kubectl apply -f k8s/
```

## 🛠️ Development Tools

- **Frontend**: Angular CLI, VS Code, Chrome DevTools
- **Backend**: Visual Studio 2022, Rider, SQL Server Management Studio
- **API Testing**: Postman, REST Client
- **Monitoring**: Application Insights, Azure Monitor
- **Logging**: Serilog, Seq

## 📝 API Documentation

Interactive API documentation available at:

- Swagger UI: https://localhost:7001/swagger
- OpenAPI spec: https://localhost:7001/swagger/v1/swagger.json

## 🤝 Contributing

1. Fork the repository
2. Create feature branch: `git checkout -b feature/amazing-feature`
3. Commit changes: `git commit -m 'Add amazing feature'`
4. Push to branch: `git push origin feature/amazing-feature`
5. Open Pull Request

## 📄 License

MIT License - See LICENSE file for details

## 👥 Team

- **Frontend Lead**: Angular 17 + Signals specialist
- **Backend Lead**: .NET Core 8 architect
- **DevOps**: Azure + Kubernetes expert
- **AI/ML**: Azure OpenAI integration specialist

## 🔗 Related Projects

- [Modern HRM ERP .NET 2018](../../Modern_2018_2022/HRM_ERP_DotNet_2018_Implementation/)
- [AI Workflow Orchestrator 2025](../AIWorkflowOrchestrator_NodeJS_2025_Implementation/)

---

**Project Year**: 2024  
**Status**: Production Ready  
**Last Updated**: November 2025
