import { ChangeDetectorRef, Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Brand } from '../Models/Brand.model';
import { Category } from '../Models/Category.model';
import { PackagingType } from '../Models/PackagingType.model';
import { Product } from '../Models/Product.model';
import { BrandServices } from '../Services/brand-services';
import { CartServices } from '../Services/cart-services';
import { CategoryServices } from '../Services/category-services';
import { LoginSignupServices } from '../Services/login-signup-services';
import { PackagingTypeServices } from '../Services/packaging-type-services';
import { ProductServices } from '../Services/product-services';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  allProducts: Product[] = [];
  products: Product[] = [];
  brands: Brand[] = [];
  categories: Category[] = [];
  packagingTypes: PackagingType[] = [];

  selectedCategoryId: number = 0;
  selectedBrandId: number = 0;
  selectedPackagingId: number = 0;

  message: string = '';
  errorMessage: string = '';

  constructor(
    private productServices: ProductServices,
    private brandServices: BrandServices,
    private categoryServices: CategoryServices,
    private packagingServices: PackagingTypeServices,
    private cartServices: CartServices,
    public authServices: LoginSignupServices,
    private router: Router,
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
        this.allProducts = Response;
        this.applyFilters();
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading products:', Error);
        this.errorMessage = 'Failed to load menu items';
        this.cdr.detectChanges();
      }
    );
  }

  filterByCategory(categoryId: number): void {
    this.selectedCategoryId = categoryId;
    this.message = '';
    this.errorMessage = '';
    this.applyFilters();
  }

  filterByBrand(brandId: number): void {
    this.selectedBrandId = brandId;
    this.message = '';
    this.errorMessage = '';
    this.applyFilters();
  }

  filterByPackaging(packagingId: number): void {
    this.selectedPackagingId = packagingId;
    this.message = '';
    this.errorMessage = '';
    this.applyFilters();
  }

  resetFilters(): void {
    this.selectedCategoryId = 0;
    this.selectedBrandId = 0;
    this.selectedPackagingId = 0;
    this.message = '';
    this.errorMessage = '';
    this.products = this.allProducts;
  }

  applyFilters(): void {
    const filtered: Product[] = [];

    for (let i = 0; i < this.allProducts.length; i++) {
      const p = this.allProducts[i];
      let match = true;

      if (this.selectedCategoryId !== 0 && p.categoryId !== this.selectedCategoryId) {
        match = false;
      }
      if (this.selectedBrandId !== 0 && p.brandId !== this.selectedBrandId) {
        match = false;
      }
      if (this.selectedPackagingId !== 0 && p.packagingId !== this.selectedPackagingId) {
        match = false;
      }

      if (match) {
        filtered.push(p);
      }
    }

    this.products = filtered;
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

  addToCart(product: Product): void {
    this.message = '';
    this.errorMessage = '';

    if (!this.authServices.isLoggedIn()) {
      this.router.navigate(['/Login']);
      return;
    }

    if (this.authServices.getRole() !== 'Customer') {
      this.errorMessage = 'Only Customer accounts can add items to cart';
      return;
    }

    this.cartServices.AddItem({ productId: product.productId, quantity: 1 }).subscribe(
      (Response) => {
        console.log('Added to cart:', Response);
        this.message = product.productName + ' added to cart';
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Add to cart error:', Error);
        this.errorMessage = 'Unable to add item to cart';
        this.cdr.detectChanges();
      }
    );
  }
}
