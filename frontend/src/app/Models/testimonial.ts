// Static preview content for the home page. There is no backend for testimonials yet.
export interface Testimonial {
  quote: string;
  name: string;
  role: string;
  photoUrl: string;
  columnClass: string;
  halfStar?: boolean;
}