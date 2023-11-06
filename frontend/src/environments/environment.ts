export const environment = {
  production: false,
  apiUrl: 'http://localhost:7001/api/v1',
  azureAdConfig: {
    clientId: 'your-client-id',
    authority: 'https://login.microsoftonline.com/your-tenant-id',
    redirectUri: 'http://localhost:4200',
    scopes: ['openid', 'profile', 'email']
  }
};
