import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Category } from '../Models/Category.model';
import { CategoryServices } from '../Services/category-services';

@Component({
  selector: 'app-categories',
  imports: [ReactiveFormsModule],
  templateUrl: './categories.html',
  styleUrl: './categories.css',
})
export class Categories {
  categories: Category[] = [];
  categoryForm: FormGroup;
  editId: number = -1;
  message: string = '';
  errorMessage: string = '';

  constructor(
    private services: CategoryServices,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {
    this.categoryForm = this.fb.group({
      categoryName: ['', Validators.required],
      isActive: [true],
    });
  }

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.services.GetCategoryList().subscribe(
      (Response) => {
        this.categories = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading categories:', Error);
        this.errorMessage = 'Failed to load categories';
        this.cdr.detectChanges();
      }
    );
  }

  onSave(): void {
    this.message = '';
    this.errorMessage = '';

    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    if (this.editId === -1) {
      this.services.AddCategory(this.categoryForm.value).subscribe(
        (Response) => {
          console.log('Category added:', Response);
          this.message = 'Category added successfully';
          this.cancelEdit();
          this.loadCategories();
          this.cdr.detectChanges();
        },
        (Error) => {
          console.error('Error adding category:', Error);
          this.errorMessage = 'Unable to add category';
          this.cdr.detectChanges();
        }
      );
    } else {
      this.services.UpdateCategory(this.editId, this.categoryForm.value).subscribe(
        (Response) => {
          console.log('Category updated:', Response);
          this.message = 'Category updated successfully';
          this.cancelEdit();
          this.loadCategories();
          this.cdr.detectChanges();
        },
        (Error) => {
          console.error('Error updating category:', Error);
          this.errorMessage = 'Unable to update category';
          this.cdr.detectChanges();
        }
      );
    }
  }

  onEdit(category: Category): void {
    this.message = '';
    this.errorMessage = '';
    this.editId = category.categoryId;
    this.categoryForm.patchValue({
      categoryName: category.categoryName,
      isActive: category.isActive,
    });
  }

  cancelEdit(): void {
    this.editId = -1;
    this.categoryForm.reset({
      categoryName: '',
      isActive: true,
    });
  }

  onDelete(id: number): void {
    this.message = '';
    this.errorMessage = '';

    this.services.DeleteCategory(id).subscribe(
      (Response) => {
        console.log(Response);
        this.message = 'Category deleted successfully';
        if (this.editId === id) {
          this.cancelEdit();
        }
        this.loadCategories();
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error deleting category:', Error);
        this.errorMessage = 'Cannot delete category linked to products. Edit and uncheck Active instead.';
        this.cdr.detectChanges();
      }
    );
  }
}
