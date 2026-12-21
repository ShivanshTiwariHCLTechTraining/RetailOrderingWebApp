import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Brand } from '../Models/Brand.model';
import { BrandServices } from '../Services/brand-services';

@Component({
  selector: 'app-brands',
  imports: [ReactiveFormsModule],
  templateUrl: './brands.html',
  styleUrl: './brands.css',
})
export class Brands {
  brands: Brand[] = [];
  brandForm: FormGroup;
  editId: number = -1;
  message: string = '';
  errorMessage: string = '';

  constructor(
    private services: BrandServices,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {
    this.brandForm = this.fb.group({
      brandName: ['', Validators.required],
      isActive: [true],
    });
  }

  ngOnInit(): void {
    this.loadBrands();
  }

  loadBrands(): void {
    this.services.GetBrandList().subscribe(
      (Response) => {
        this.brands = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading brands:', Error);
        this.errorMessage = 'Failed to load brands';
        this.cdr.detectChanges();
      }
    );
  }

  onSave(): void {
    this.message = '';
    this.errorMessage = '';

    if (this.brandForm.invalid) {
      this.brandForm.markAllAsTouched();
      return;
    }

    if (this.editId === -1) {
      this.services.AddBrand(this.brandForm.value).subscribe(
        (Response) => {
          console.log('Brand added:', Response);
          this.message = 'Brand added successfully';
          this.cancelEdit();
          this.loadBrands();
          this.cdr.detectChanges();
        },
        (Error) => {
          console.error('Error adding brand:', Error);
          this.errorMessage = 'Unable to add brand';
          this.cdr.detectChanges();
        }
      );
    } else {
      this.services.UpdateBrand(this.editId, this.brandForm.value).subscribe(
        (Response) => {
          console.log('Brand updated:', Response);
          this.message = 'Brand updated successfully';
          this.cancelEdit();
          this.loadBrands();
          this.cdr.detectChanges();
        },
        (Error) => {
          console.error('Error updating brand:', Error);
          this.errorMessage = 'Unable to update brand';
          this.cdr.detectChanges();
        }
      );
    }
  }

  onEdit(brand: Brand): void {
    this.message = '';
    this.errorMessage = '';
    this.editId = brand.brandId;
    this.brandForm.patchValue({
      brandName: brand.brandName,
      isActive: brand.isActive,
    });
  }

  cancelEdit(): void {
    this.editId = -1;
    this.brandForm.reset({
      brandName: '',
      isActive: true,
    });
  }

  onDelete(id: number): void {
    this.message = '';
    this.errorMessage = '';

    this.services.DeleteBrand(id).subscribe(
      (Response) => {
        console.log(Response);
        this.message = 'Brand deleted successfully';
        if (this.editId === id) {
          this.cancelEdit();
        }
        this.loadBrands();
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error deleting brand:', Error);
        this.errorMessage = 'Cannot delete brand linked to products. Edit and uncheck Active instead.';
        this.cdr.detectChanges();
      }
    );
  }
}
