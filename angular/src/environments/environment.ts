import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

export const environment = {
  production: false,
  application: {
    baseUrl,
    name: 'EM',
    logoUrl: '',
  },
  oAuthConfig: {
    issuer: 'https://localhost:44313/',
    redirectUri: baseUrl,
    clientId: 'EM_App',
    responseType: 'code',
    scope: 'offline_access EM',
    requireHttps: true,
  },
  apis: {
    default: {
      url: 'https://localhost:44313',
      rootNamespace: 'CodersBuilder.EM',
    },
  },
} as Environment;
