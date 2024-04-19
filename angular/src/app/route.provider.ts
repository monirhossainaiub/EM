import { RoutesService, eLayoutType } from '@abp/ng.core';
import { APP_INITIALIZER } from '@angular/core';

export const APP_ROUTE_PROVIDER = [
  { provide: APP_INITIALIZER, useFactory: configureRoutes, deps: [RoutesService], multi: true },
];

function configureRoutes(routesService: RoutesService) {
  return () => {
    routesService.add([
      {
        path: '/',
        name: '::Menu:Home',
        iconClass: 'fas fa-home',
        order: 1,
        layout: eLayoutType.application,
      },
      {
        path: '/student-management',
        name: '::Menu:StudentManagement',
        iconClass: 'fas fa-people',
        order: 2,
        layout: eLayoutType.application,
      },
      {
        path: '/students',
        name: '::Menu:Students',
        parentName: '::Menu:StudentManagement',
        layout: eLayoutType.application
      },
      {
        path: '/groups',
        name: '::Menu:Groups',
        parentName: '::Menu:StudentManagement',
        layout: eLayoutType.application
      },
      {
        path: '/classes',
        name: '::Menu:Classes',
        parentName: '::Menu:StudentManagement',
        layout: eLayoutType.application
      }
    ]);
  };
}
