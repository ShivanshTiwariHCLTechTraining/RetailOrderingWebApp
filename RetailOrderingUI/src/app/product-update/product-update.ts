import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Brand } from '../Models/Brand.model';
import { Category } from '../Models/Category.model';
import { PackagingType } from '../Models/PackagingType.model';
import { ProductDTO } from '../Models/Product.model';
import { BrandServices } from '../Services/brand-services';
import { CategoryServices } from '../Services/category-services';
import { PackagingTypeServices } from '../Services/packaging-type-services';
import { ProductServices } from '../Services/product-services';

@Component({
  selector: 'app-product-update',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './product-update.html',
  styleUrl: './product-update.css',
})
export class ProductUpdate {
  updateForm: FormGroup;
  productId: number = -1;
  brands: Brand[] = [];
  categories: Category[] = [];
  packagingTypes: PackagingType[] = [];
  errorMessage: string = '';

  constructor(
    private routerParam: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    private services: ProductServices,
    private brandServices: BrandServices,
    private categoryServices: CategoryServices,
    private packagingServices: PackagingTypeServices,
    private cdr: ChangeDetectorRef
  ) {
    this.updateForm = this.fb.group({
      productId: [{ value: 0, disabled: true }],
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
    this.productId = Number(this.routerParam.snapshot.paramMap.get('id'));
    this.updateForm.patchValue({ productId: this.productId });

    this.loadBrands();
    this.loadCategories();
    this.loadPackagingTypes();
    this.loadProduct();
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

  loadProduct(): void {
    this.services.GetProductById(this.productId).subscribe(
      (Response) => {
        this.updateForm.patchValue({
          productId: Response.productId,
          productName: Response.productName,
          size: Response.size,
          price: Response.price,
          stockQuantity: Response.stockQuantity,
          imageUrl: Response.imageUrl || '',
          isActive: Response.isActive,
          brandId: Response.brandId,
          categoryId: Response.categoryId,
          packagingId: Response.packagingId,
        });
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading product:', Error);
        this.errorMessage = 'Product not found';
        this.cdr.detectChanges();
      }
    );
  }

  UpdateById(): void {
    this.errorMessage = '';

    if (this.updateForm.invalid) {
      this.updateForm.markAllAsTouched();
      return;
    }

    const raw = this.updateForm.value;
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

    this.services.UpdateProduct(Number(this.productId), payload).subscribe(
      (Response) => {
        console.log('Updated successfully:', Response);
        this.router.navigate(['/admin/products']);
      },
      (Error) => {
        console.error('Update error:', Error);
        this.errorMessage = 'Unable to update product';
        this.cdr.detectChanges();
      }
    );
  }
}
