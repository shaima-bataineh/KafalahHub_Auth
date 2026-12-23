import { DOCUMENT, Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import { ReportRange } from '../../Models/report';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ReportService {
  private readonly http = inject(HttpClient);
  private readonly document = inject(DOCUMENT);

  download({ from, to }: ReportRange) {
    return this.http
      .get(`${environment.apiUrl}/Reports/donations`, {
        params: { from, to },
        responseType: 'blob',
        transferCache: false,
      })
      .pipe(
        map((file) => {
          if (!file.size || file.type.split(';')[0] !== 'application/pdf') {
            throw new Error('Invalid report response');
          }
          const link = this.document.createElement('a');
          const url = URL.createObjectURL(file);
          try {
            link.href = url;
            link.download =
              'donations-report-' +
              from.replaceAll('-', '') +
              '-' +
              to.replaceAll('-', '') +
              '.pdf';
            this.document.body.appendChild(link);
            link.click();
            return link.download;
          } finally {
            link.remove();
            // Let the browser start consuming the blob before releasing the URL.
            setTimeout(() => URL.revokeObjectURL(url), 1000);
          }
        }),
      );
  }
}
