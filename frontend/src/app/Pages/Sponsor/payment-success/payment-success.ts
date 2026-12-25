import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { PaymentService } from '../../../Core/Services/Payments/payment-service';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { DonationResponseDto } from '../../../Models/payment';

@Component({
  imports: [RouterLink, CurrencyPipe, DatePipe],
  selector: 'app-payment-success',
  styleUrl: './payment-success.css',
  templateUrl: './payment-success.html',
})
export class PaymentSuccess implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly paymentService = inject(PaymentService);

  readonly loading = signal(true);
  readonly error = signal('');
  readonly donation = signal<DonationResponseDto | null>(null);

  private orderId: string | null = null;

  ngOnInit(): void {
    this.orderId = this.route.snapshot.queryParamMap.get('token');
    this.capture();
  }

  capture(): void {
    if (!this.orderId) {
      this.loading.set(false);
      this.error.set('Missing PayPal order token. Please check your donations history.');
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.paymentService
      .captureOrder(this.orderId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (res) => {
          this.donation.set(res);
        },
        error: (err) => {
          console.error('Payment capture failed:', err);
          this.error.set(apiErrorMessage(err));
        },
      });
  }
}
