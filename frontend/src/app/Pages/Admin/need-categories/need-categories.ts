
import { Component, inject, OnInit, signal } from '@angular/core';
import { NeedCategoryService } from '../../../Core/Services/need-category';
import { NeedCategory } from '../../../Models/need-category';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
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
    this.showForm = true;
  }

  closeForm(): void {
    this.showForm = false;
    this.editingCategoryId = null;
    this.duplicateError = '';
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

    this.categoryService.create(request).subscribe({
      next: (response) => {
        this.categories.update(categories => [...categories, response]);
        this.closeForm();
        this.successMessage='Category created successfully.';
      },
      error: (error) => {
        console.error('Failed to create category:', error);
      }
    });
  }

  // Update category
  updateCategory(): void {
    if (this.editingCategoryId === null) return;

    const request = {
      name: this.category.name.trim(),
      description: this.category.description.trim() || null
    };

    if (this.isDuplicate(request.name, this.editingCategoryId)) {
      this.duplicateError = 'This category already exists.';
      return;
    }

    this.duplicateError = '';

    this.categoryService.update(this.editingCategoryId, request).subscribe({
      next: () => {
        this.categories.update(categories =>
          categories.map(c =>
            c.id === this.editingCategoryId
              ? { ...c, ...request } : c
          )
        );

        this.closeForm();
        this.successMessage ='Category updated successfully'
      },
      error: (error) => {
        console.error('Failed to update category:', error);
      }
    });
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
      this.deleteError= 'Could not delete this category. It may be currently in use.';
    }
  });
}
}
