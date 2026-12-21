import { ChangeDetectorRef, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Brand } from '../Models/Brand.model';
import { Category } from '../Models/Category.model';
import { PackagingType } from '../Models/PackagingType.model';
import { Product } from '../Models/Product.model';
import { BrandServices } from '../Services/brand-services';
import { CategoryServices } from '../Services/category-services';
import { PackagingTypeServices } from '../Services/packaging-type-services';
import { ProductServices } from '../Services/product-services';

@Component({
  selector: 'app-products',
  imports: [RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products {
  products: Product[] = [];
  brands: Brand[] = [];
  categories: Category[] = [];
  packagingTypes: PackagingType[] = [];
  message: string = '';
  errorMessage: string = '';

  constructor(
    private productServices: ProductServices,
    private brandServices: BrandServices,
    private categoryServices: CategoryServices,
    private packagingServices: PackagingTypeServices,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadBrands();
    this.loadCategories();
    this.loadPackagingTypes();
    this.loadProducts();
  }

  loadProducts(): void {
    this.productServices.GetProductList().subscribe(
      (Response) => {
        this.products = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading products:', Error);
        this.errorMessage = 'Failed to load products';
        this.cdr.detectChanges();
      }
    );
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

  getBrandName(id: number): string {
    for (let i = 0; i < this.brands.length; i++) {
      if (this.brands[i].brandId === id) {
        return this.brands[i].brandName;
      }
    }
    return '';
  }

  getCategoryName(id: number): string {
    for (let i = 0; i < this.categories.length; i++) {
      if (this.categories[i].categoryId === id) {
        return this.categories[i].categoryName;
      }
    }
    return '';
  }

  getPackagingName(id: number): string {
    for (let i = 0; i < this.packagingTypes.length; i++) {
      if (this.packagingTypes[i].packagingId === id) {
        return this.packagingTypes[i].packagingName;
      }
    }
    return '';
  }

  onDelete(id: number): void {
    this.message = '';
    this.errorMessage = '';

    this.productServices.DeleteProduct(id).subscribe(
      (Response) => {
        console.log(Response);
        this.message = 'Product deleted successfully';
        this.loadProducts();
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error deleting product:', Error);
        this.errorMessage = 'Cannot delete product linked to existing orders. Edit and uncheck Active instead.';
        this.cdr.detectChanges();
      }
    );
  }
}
