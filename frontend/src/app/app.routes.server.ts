import { RenderMode, ServerRoute } from '@angular/ssr';

// Keep private views out of the prerendered HTML when authentication is added.
export const serverRoutes: ServerRoute[] = [
  { path: 'admin/**', renderMode: RenderMode.Client },
  { path: 'staff/**', renderMode: RenderMode.Client },
  { path: 'sponsor/**', renderMode: RenderMode.Client },
  { path: 'donate', renderMode: RenderMode.Client },
  { path: 'reset-password', renderMode: RenderMode.Client },
  { path: '', renderMode: RenderMode.Prerender },
  { path: 'children', renderMode: RenderMode.Prerender },
  { path: 'login', renderMode: RenderMode.Prerender },
  { path: 'register', renderMode: RenderMode.Prerender },
  // Render dynamic IDs, donation query parameters and unknown URLs on request.
  { path: '**', renderMode: RenderMode.Server },
];