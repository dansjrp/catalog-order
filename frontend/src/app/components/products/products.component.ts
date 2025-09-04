import { CommonModule } from '@angular/common';
import { Component, OnInit, TemplateRef } from '@angular/core';
import { FormsModule, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Product } from '../../models/product.model';
import { ProductService } from '../../services/product.service';
import { BsModalRef, BsModalService, ModalModule } from 'ngx-bootstrap/modal';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    ModalModule
  ],
  templateUrl: './products.component.html',
  styleUrls: ['./products.component.scss']
})
export class ProductsComponent implements OnInit {
  products: Product[] = [];
  currentPage = 1;
  pageSize = 10;
  totalItems = 0;
  totalPages = 0;
  modalRef?: BsModalRef;
  productForm: FormGroup;
  editingProduct: Product | null = null;
  errorMessage: string = '';
  isLoading: boolean = false;

  constructor(
    private productService: ProductService,
    private modalService: BsModalService,
    private formBuilder: FormBuilder
  ) {
    this.productForm = this.formBuilder.group({
      name: ['', Validators.required],
      sku: ['', Validators.required],
      price: ['', [Validators.required, Validators.min(0)]],
      stockQuantity: ['', [Validators.required, Validators.min(0)]]
    });
  }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.productService.getProducts(this.currentPage, this.pageSize).subscribe({
      next: (response) => {
        if (response.codRetorno === 0 && response.data) {
          this.products = response.data.items;
          this.totalItems = response.data.totalItems;
          this.totalPages = response.data.totalPages;
        } else {
          console.error('Error loading products:', response.mensagem);
          this.products = [];
        }
      },
      error: (error) => {
        console.error('Error loading products:', error);
        this.products = [];
      }
    });
  }

  openProductModal(template: TemplateRef<any>, product?: Product): void {
    this.errorMessage = ''; // Clear any previous errors
    this.isLoading = false; // Reset loading state

    if (product) {
      this.editingProduct = product;
      this.productForm.patchValue({
        name: product.name,
        sku: product.sku,
        price: product.price,
        stockQuantity: product.stockQuantity
      });
      // Disable SKU field in edit mode
      this.productForm.get('sku')?.disable();
    } else {
      this.editingProduct = null;
      this.productForm.reset();
      this.productForm.get('sku')?.enable();
    }
    this.modalRef = this.modalService.show(template);
  }

  onSubmit(): void {
    if (this.productForm.valid) {
      const formValue = this.productForm.getRawValue();
      this.isLoading = true;
      this.errorMessage = ''; // Clear any previous errors
      
      if (this.editingProduct?.id) {
        // Update existing product
        this.productService.updateProduct(this.editingProduct.id, formValue).subscribe({
          next: (response) => {
            this.isLoading = false;
            if (response.codRetorno === 0) {
              this.loadProducts();
              this.modalRef?.hide();
            } else {
              this.errorMessage = response.mensagem || 'Failed to update product. Please try again.';
            }
          },
          error: (error) => {
            this.isLoading = false;
            console.error('Error updating product:', error);
            this.errorMessage = this.getErrorMessage(error);
          }
        });
      } else {
        // Create new product
        this.productService.createProduct(formValue).subscribe({
          next: (response) => {
            this.isLoading = false;
            if (response.codRetorno === 0) {
              this.loadProducts();
              this.modalRef?.hide();
            } else {
              this.errorMessage = response.mensagem || 'Failed to create product. Please try again.';
            }
          },
          error: (error) => {
            this.isLoading = false;
            console.error('Error creating product:', error);
            this.errorMessage = this.getErrorMessage(error);
          }
        });
      }
    } else {
      // Mark all fields as touched to show validation errors
      this.productForm.markAllAsTouched();
      this.errorMessage = 'Please fix the validation errors before submitting.';
    }
  }

  private getErrorMessage(error: any): string {
    if (error.error?.mensagem) {
      return error.error.mensagem;
    }
    if (error.error?.message) {
      return error.error.message;
    }
    if (error.message) {
      return error.message;
    }
    if (error.status === 0) {
      return 'Unable to connect to the server. Please check your connection and try again.';
    }
    if (error.status >= 400 && error.status < 500) {
      return 'Invalid request. Please check your input and try again.';
    }
    if (error.status >= 500) {
      return 'Server error. Please try again later.';
    }
    return 'An unexpected error occurred. Please try again.';
  }

  deleteProduct(product: Product): void {
    if (product.id && confirm(`Are you sure you want to delete ${product.name}?`)) {
      this.productService.deleteProduct(product.id).subscribe({
        next: (response) => {
          if (response.codRetorno === 0) {
            this.loadProducts();
          }
        }
      });
    }
  }

  onPageChange(event: any): void {
    this.currentPage = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadProducts();
  }
}
