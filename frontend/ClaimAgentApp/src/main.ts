import { bootstrapApplication } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { AppComponent } from './app/app.component';
import { mockClaimsInterceptor } from './app/claims-search/mock-claims.interceptor';

bootstrapApplication(AppComponent, {
  providers: [provideHttpClient(withInterceptors([mockClaimsInterceptor]))]
}).catch(error => console.error(error));
