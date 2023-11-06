export const environment = {
  production: true,
  apiUrl: 'https://your-api-domain.com/api/v1',
  azureAdConfig: {
    clientId: 'your-production-client-id',
    authority: 'https://login.microsoftonline.com/your-tenant-id',
    redirectUri: 'https://your-domain.com',
    scopes: ['openid', 'profile', 'email']
  }
};
