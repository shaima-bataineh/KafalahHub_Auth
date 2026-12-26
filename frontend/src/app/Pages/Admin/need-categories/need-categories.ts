
import { Component, inject, OnInit, signal } from '@angular/core';
import { NeedCategoryService } from '../../../Core/Services/need-category';
import { NeedCategory } from '../../../Models/need-category';
import { FormsModule } from '@angular/forms';
import { CategoryImagePipe } from '../../../Shared/Pipes/category-image';
import { ImageFallback } from '../../../Shared/Directive/image-fallback';
import { Observable } from 'rxjs';
@Component({
  imports: [FormsModule, CategoryImagePipe, ImageFallback],
  selector: 'app-need-categories',
  styleUrl: './need-categories.css',
  templateUrl: './need-categories.html',
})
export class NeedCategories implements OnInit {

  private readonly categoryService = inject(NeedCategoryService);

  categories = signal<NeedCategory[]>([]);

  showForm = false;
  showDeleteModal = false;

  editingCategoryId: number | null = null;
  deletingCategoryId: number | null = null;
  deletingCategoryName ='';
  deleteError='';

  duplicateError = '';
  successMessage = '';

  category = {
    name: '',
    description: ''
  };

    // Image part of the form
  readonly maxImageSize = 5 * 1024 * 1024;
  readonly allowedImageTypes = ['image/jpeg', 'image/png', 'image/webp'];
  selectedFile: File | null = null;
  previewUrl = '';
  editingImageUrl: string | null = null;
  removeCurrentImage = false;
  imageError = '';
  saveError = '';
  saving = false;
  pageError = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (categories) => {
        this.categories.set([...categories].sort((a,b)=> a.id - b.id)

        );
      },
      error: (error) => {
        console.error('Failed to load need categories:', error);
      }
    });
  }

  // Open shared modal for creating
  openAddForm(): void {
    this.editingCategoryId = null;
    this.category = { name: '', description: '' };
    this.duplicateError = '';
    this.resetImageState(null);
    this.showForm = true;
  }

  // Open shared modal for editing
  editCategory(category: NeedCategory): void {
    this.editingCategoryId = category.id;
    this.category = {
      name: category.name,
      description: category.description ?? ''
    };
    this.duplicateError = '';
    this.resetImageState(category.imageUrl);
    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
    this.editingCategoryId = null;
    this.duplicateError = '';
    this.resetImageState(null);
  }

    onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    this.clearSelectedImage();

    if (!this.allowedImageTypes.includes(file.type)) {
      this.imageError = 'Please choose a JPG, PNG or WEBP image.';
      input.value = '';
      return;
    }
    if (file.size > this.maxImageSize) {
      this.imageError = 'The image must be 5 MB or smaller.';
      input.value = '';
      return;
    }

    this.selectedFile = file;
    this.previewUrl = URL.createObjectURL(file);
    this.removeCurrentImage = false;
  }

  clearSelectedImage(): void {
    if (this.previewUrl) URL.revokeObjectURL(this.previewUrl);
    this.selectedFile = null;
    this.previewUrl = '';
    this.imageError = '';
  }
    markImageForRemoval(): void {
    this.clearSelectedImage();
    this.removeCurrentImage = true;
  }

  private resetImageState(imageUrl: string | null): void {
    this.clearSelectedImage();
    this.editingImageUrl = imageUrl;
    this.removeCurrentImage = false;
    this.saveError = '';
  }

  saveCategory(): void {
    if (this.editingCategoryId !== null) {
      this.updateCategory();
    } else {
      this.createCategory();
    }
  }

    // Create category
  createCategory(): void {
    const request = {
      name: this.category.name.trim(),
      description: this.category.description.trim() || null
    };

    if (this.isDuplicate(request.name)) {
      this.duplicateError = 'This category already exists.';
      return;
    }

    this.duplicateError = '';
    this.startSaving();

    this.categoryService.create(request).subscribe({
      next: (created) => this.applyImage(created, 'Category created successfully.'),
      error: (error) => this.failSave(error, 'Could not create the category.')
    });
  }

  // Update category
  updateCategory(): void {
    if (this.editingCategoryId === null) return;

    const id = this.editingCategoryId;
    const current = this.categories().find(c => c.id === id);
    if (!current) return;

    const request = {
      name: this.category.name.trim(),
      description: this.category.description.trim() || null
    };

    if (this.isDuplicate(request.name, id)) {
      this.duplicateError = 'This category already exists.';
      return;
    }

    this.duplicateError = '';
    this.startSaving();

    this.categoryService.update(id, request).subscribe({
      next: () => this.applyImage({ ...current, ...request }, 'Category updated successfully.'),
      error: (error) => this.failSave(error, 'Could not update the category.')
    });
  }

    private startSaving(): void {
    this.saving = true;
    this.saveError = '';
    this.pageError = '';
    this.successMessage = '';
  }

  private failSave(error: { error?: { detail?: string } }, fallback: string): void {
    console.error(fallback, error);
    this.saving = false;
    this.saveError = error?.error?.detail ?? fallback;
  }

  // Upload or remove the image once the category data is saved
  private applyImage(saved: NeedCategory, message: string): void {
    let image$: Observable<NeedCategory> | null = null;

    if (this.selectedFile) {
      image$ = this.categoryService.setImage(saved.id, this.selectedFile);
    } else if (this.removeCurrentImage && saved.imageUrl) {
      image$ = this.categoryService.removeImage(saved.id);
    }

    if (!image$) {
      this.finishSave(saved, message);
      return;
    }

    image$.subscribe({
      next: (withImage) => this.finishSave(withImage, message),
      error: (error) => {
        // The category is saved; only the image failed.
        this.finishSave(saved, message);
        this.successMessage = '';
        this.pageError = `Category saved, but the image failed: ${error?.error?.detail ?? 'please try again.'}`;
      }
    });
  }

  private finishSave(saved: NeedCategory, message: string): void {
    this.categories.update(list =>
      list.some(c => c.id === saved.id)
        ? list.map(c => (c.id === saved.id ? saved : c))
        : [...list, saved]
    );
    this.saving = false;
    this.closeForm();
    this.successMessage = message;
  }


  // Check duplicate category name
  private isDuplicate(name: string, excludeId?: number): boolean {
    return this.categories().some(c =>
      c.id !== excludeId &&
      c.name.trim().toLowerCase() === name.toLowerCase()
    );
  }

  // Open delete confirmation
  openDeleteModal(category: NeedCategory): void {
    this.deletingCategoryId = category.id;
    this.deletingCategoryName= category.name;
    this.deleteError = '';
    this.showDeleteModal = true;
    
  }

  closeDeleteModal(): void {
    this.showDeleteModal = false;
    this.deletingCategoryId = null;
    this.deletingCategoryName ='';
    this.deleteError='';
  }
  //delet method
  deleteCategory(): void {
  if (this.deletingCategoryId === null) return;

  const id = this.deletingCategoryId;

  this.categoryService.delete(id).subscribe({
    next: () => {
      this.categories.update(categories =>
        categories.filter(category => category.id !== id)
      );

      this.closeDeleteModal();
      this.successMessage = 'Category deleted successfully.';
    },
    error: (error) => {
      console.error('Failed to delete category:', error);
      this.deleteError = error?.error?.detail ?? 'Could not delete this category. Please try again.';
    }
  });
}
}
