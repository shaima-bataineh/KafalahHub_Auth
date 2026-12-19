// Public fields only. Keep any future staff response in a separate model.
export interface PublicChild {
  id: number;
  firstName: string;
  age: number;
  city: string;
  photoUrl: string | null;
  story: string;
}

export interface NeedCategory {
  id: number;
  name: string;
  description: string;
}

export interface PublicChildDetails extends PublicChild {
  monthlyNeed: number;
  needs: NeedCategory[];
}
