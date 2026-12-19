import { Injectable } from '@angular/core';
import { NeedCategory, PublicChildDetails } from '../../Models/beneficiary';

// Local template fixtures. Never mix these IDs with server IDs or payment requests.
@Injectable({ providedIn: 'root' })
export class PreviewCatalog {
  readonly categories: NeedCategory[] = [
    { id: 1, name: 'Education', description: 'Help cover school fees, textbooks, and tutoring.' },
    { id: 2, name: 'Health', description: 'Support checkups, dental care, and medicine.' },
    { id: 3, name: 'Food', description: 'Provide healthy meals and monthly food parcels.' },
    { id: 4, name: 'Clothing', description: 'Supply school uniforms, shoes, and winter coats.' },
    {
      id: 5,
      name: 'Housing',
      description: 'Contribute to rent, heating, and essential utilities.',
    },
  ];

  readonly children: PublicChildDetails[] = [
    {
      id: 1,
      firstName: 'Mira',
      age: 8,
      city: 'Amman',
      photoUrl: 'images/art.webp',
      story: 'Mira paints the view from her window and loves sharing her drawings with classmates.',
      monthlyNeed: 40,
      needs: [this.categories[0], this.categories[2]],
    },
    {
      id: 2,
      firstName: 'Omar',
      age: 11,
      city: 'Irbid',
      photoUrl: 'images/football.webp',
      story: 'Omar plays goalkeeper after school. He hopes to coach a team of his own one day.',
      monthlyNeed: 55,
      needs: [this.categories[1], this.categories[3]],
    },
    {
      id: 3,
      firstName: 'Noor',
      age: 9,
      city: 'Zarqa',
      photoUrl: 'images/reading.webp',
      story: 'Noor borrows a new book every week and writes short stories about the characters.',
      monthlyNeed: 45,
      needs: [this.categories[0], this.categories[4]],
    },
    {
      id: 4,
      firstName: 'Laith',
      age: 10,
      city: 'Amman',
      photoUrl: 'images/garden.webp',
      story: 'Laith is growing mint and tomatoes at home. Every morning he checks for new leaves.',
      monthlyNeed: 50,
      needs: [this.categories[2], this.categories[3]],
    },
    {
      id: 5,
      firstName: 'Hala',
      age: 12,
      city: 'Irbid',
      photoUrl: 'images/music.webp',
      story: 'Hala enjoys learning songs by ear and likes to play music for her friends.',
      monthlyNeed: 55,
      needs: [this.categories[1], this.categories[0]],
    },
    {
      id: 6,
      firstName: 'Zaid',
      age: 7,
      city: 'Aqaba',
      photoUrl: 'images/learning.webp',
      story: 'Zaid asks a lot of questions in science class, especially about life in the sea.',
      monthlyNeed: 35,
      needs: [this.categories[4], this.categories[0]],
    },
  ];

  findChild(id: string) {
    return this.children.find((child) => String(child.id) === id);
  }
}
