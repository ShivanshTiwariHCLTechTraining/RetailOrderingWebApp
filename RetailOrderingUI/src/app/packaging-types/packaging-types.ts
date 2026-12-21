import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { PackagingType } from '../Models/PackagingType.model';
import { PackagingTypeServices } from '../Services/packaging-type-services';

@Component({
  selector: 'app-packaging-types',
  imports: [ReactiveFormsModule],
  templateUrl: './packaging-types.html',
  styleUrl: './packaging-types.css',
})
export class PackagingTypes {
  packagingTypes: PackagingType[] = [];
  packagingForm: FormGroup;
  editId: number = -1;
  message: string = '';
  errorMessage: string = '';

  constructor(
    private services: PackagingTypeServices,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {
    this.packagingForm = this.fb.group({
      packagingName: ['', Validators.required],
      isActive: [true],
    });
  }

  ngOnInit(): void {
    this.loadPackagingTypes();
  }

  loadPackagingTypes(): void {
    this.services.GetPackagingTypeList().subscribe(
      (Response) => {
        this.packagingTypes = Response;
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error loading packaging types:', Error);
        this.errorMessage = 'Failed to load packaging types';
        this.cdr.detectChanges();
      }
    );
  }

  onSave(): void {
    this.message = '';
    this.errorMessage = '';

    if (this.packagingForm.invalid) {
      this.packagingForm.markAllAsTouched();
      return;
    }

    if (this.editId === -1) {
      this.services.AddPackagingType(this.packagingForm.value).subscribe(
        (Response) => {
          console.log('Packaging type added:', Response);
          this.message = 'Packaging type added successfully';
          this.cancelEdit();
          this.loadPackagingTypes();
          this.cdr.detectChanges();
        },
        (Error) => {
          console.error('Error adding packaging type:', Error);
          this.errorMessage = 'Unable to add packaging type';
          this.cdr.detectChanges();
        }
      );
    } else {
      this.services.UpdatePackagingType(this.editId, this.packagingForm.value).subscribe(
        (Response) => {
          console.log('Packaging type updated:', Response);
          this.message = 'Packaging type updated successfully';
          this.cancelEdit();
          this.loadPackagingTypes();
          this.cdr.detectChanges();
        },
        (Error) => {
          console.error('Error updating packaging type:', Error);
          this.errorMessage = 'Unable to update packaging type';
          this.cdr.detectChanges();
        }
      );
    }
  }

  onEdit(item: PackagingType): void {
    this.message = '';
    this.errorMessage = '';
    this.editId = item.packagingId;
    this.packagingForm.patchValue({
      packagingName: item.packagingName,
      isActive: item.isActive,
    });
  }

  cancelEdit(): void {
    this.editId = -1;
    this.packagingForm.reset({
      packagingName: '',
      isActive: true,
    });
  }

  onDelete(id: number): void {
    this.message = '';
    this.errorMessage = '';

    this.services.DeletePackagingType(id).subscribe(
      (Response) => {
        console.log(Response);
        this.message = 'Packaging type deleted successfully';
        if (this.editId === id) {
          this.cancelEdit();
        }
        this.loadPackagingTypes();
        this.cdr.detectChanges();
      },
      (Error) => {
        console.error('Error deleting packaging type:', Error);
        this.errorMessage = 'Cannot delete packaging type linked to products. Edit and uncheck Active instead.';
        this.cdr.detectChanges();
      }
    );
  }
}
