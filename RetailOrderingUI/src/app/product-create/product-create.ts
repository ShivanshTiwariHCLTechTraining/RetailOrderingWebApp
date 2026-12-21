import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Brand } from '../Models/Brand.model';
import { Category } from '../Models/Category.model';
import { PackagingType } from '../Models/PackagingType.model';
import { ProductDTO } from '../Models/Product.model';
import { BrandServices } from '../Services/brand-services';
import { CategoryServices } from '../Services/category-services';
import { PackagingTypeServices } from '../Services/packaging-type-services';
import { ProductServices } from '../Services/product-services';

@Component({
  selector: 'app-product-create',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './product-create.html',
  styleUrl: './product-create.css',
})
export class ProductCreate {
  productForm: FormGroup;
  brands: Brand[] = [];
  categories: Category[] = [];
  packagingTypes: PackagingType[] = [];
  errorMessage: string = '';

  constructor(
    private services: ProductServices,
    private brandServices: BrandServices,
    private categoryServices: CategoryServices,
    private packagingServices: PackagingTypeServices,
    private router: Router,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {
    this.productForm = this.fb.group({
      productName: ['', Validators.required],
      size: ['', Validators.required],
      price: [0, [Validators.required, Validators.min(1)]],
      stockQuantity: [0, [Validators.required, Validators.min(0)]],
      imageUrl: [''],
      isActive: [true],
      brandId: [0, [Validators.required, Validators.min(1)]],
      categoryId: [0, [Validators.required, Validators.min(1)]],
      packagingId: [0, [Validators.required, Validators.min(1)]],
    });
  }

  ngOnInit(): void {
    this.loadBrands();
    this.loadCategories();
    this.loadPackagingTypes();
  }

  loadBrands(): void {
    this.brandServices.GetBrandList().subscribe(
      (Response) => {
        this.brands = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading brands:', Error);
      }
    );
  }

  loadCategories(): void {
    this.categoryServices.GetCategoryList().subscribe(
      (Response) => {
        this.categories = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading categories:', Error);
      }
    );
  }

  loadPackagingTypes(): void {
    this.packagingServices.GetPackagingTypeList().subscribe(
      (Response) => {
        this.packagingTypes = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading packaging types:', Error);
      }
    );
  }

  onSave(): void {
    this.errorMessage = '';

    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const raw = this.productForm.value;
    const payload: ProductDTO = {
      productName: raw.productName,
      size: raw.size,
      price: Number(raw.price),
      stockQuantity: Number(raw.stockQuantity),
      imageUrl: raw.imageUrl && raw.imageUrl.trim() !== '' ? raw.imageUrl.trim() : null,
      isActive: raw.isActive,
      brandId: Number(raw.brandId),
      categoryId: Number(raw.categoryId),
      packagingId: Number(raw.packagingId),
    };

    this.services.AddProduct(payload).subscribe(
      (Response) => {
        console.log('Product saved successfully:', Response);
        this.router.navigate(['/admin/products']);
      },
      (Error) => {
        console.error('Error saving product:', Error);
        this.errorMessage = 'Unable to save product. Check all selected fields.';
        this.cdr.detectChanges();
      }
    );
  }
}
