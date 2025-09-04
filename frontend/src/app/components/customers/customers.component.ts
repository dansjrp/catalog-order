import { CommonModule } from '@angular/common';
import { Component, OnInit, TemplateRef } from '@angular/core';
import { FormsModule, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Customer } from '../../models/customer.model';
import { CustomerService } from '../../services/customer.service';
import { BsModalRef, BsModalService, ModalModule } from 'ngx-bootstrap/modal';

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    ModalModule
  ],
  templateUrl: './customers.component.html',
  styleUrls: ['./customers.component.scss']
})
export class CustomersComponent implements OnInit {
  customers: Customer[] = [];
  currentPage = 1;
  pageSize = 10;
  totalItems = 0;
  totalPages = 0;
  modalRef?: BsModalRef;
  customerForm: FormGroup;
  editingCustomer: Customer | null = null;
  errorMessage: string = '';
  isLoading: boolean = false;

  constructor(
    private customerService: CustomerService,
    private modalService: BsModalService,
    private formBuilder: FormBuilder
  ) {
    this.customerForm = this.formBuilder.group({
      name: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      document: ['', [Validators.required]]
    });
  }

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    this.customerService.getCustomers(this.currentPage, this.pageSize).subscribe({
      next: (response) => {
        if (response.codRetorno === 0 && response.data) {
          this.customers = response.data.items;
          this.totalItems = response.data.totalItems;
          this.totalPages = response.data.totalPages;
        } else {
          console.error('Error loading customers:', response.mensagem);
          this.customers = [];
        }
      },
      error: (error) => {
        console.error('Error loading customers:', error);
        this.customers = [];
      }
    });
  }

  openCustomerModal(template: TemplateRef<any>, customer?: Customer): void {
    this.errorMessage = ''; // Clear any previous errors
    this.isLoading = false; // Reset loading state

    if (customer) {
      this.editingCustomer = customer;
      this.customerForm.patchValue({
        name: customer.name,
        email: customer.email,
        document: customer.document
      });
    } else {
      this.editingCustomer = null;
      this.customerForm.reset();
    }
    this.modalRef = this.modalService.show(template);
  }

  onSubmit(): void {
    if (this.customerForm.valid) {
      const formValue = this.customerForm.value;
      this.errorMessage = ''; // Clear any previous errors
      this.isLoading = true;
      
      if (this.editingCustomer?.id) {
        // Update existing customer
        this.customerService.updateCustomer(this.editingCustomer.id, formValue).subscribe({
          next: (response) => {
            this.isLoading = false;
            if (response.codRetorno === 0) {
              this.loadCustomers();
              this.modalRef?.hide();
            } else {
              this.errorMessage = response.mensagem || 'Failed to update customer. Please try again.';
            }
          },
          error: (error) => {
            this.isLoading = false;
            console.error('Error updating order:', error);
            this.errorMessage = this.getErrorMessage(error);
          }
        });
      } else {
        // Create new customer
        this.customerService.createCustomer(formValue).subscribe({
          next: (response) => {
            this.isLoading = false;
            if (response.codRetorno === 0) {
              this.loadCustomers();
              this.modalRef?.hide();
            } else {
              this.errorMessage = response.mensagem || 'Failed to create customer. Please try again.';
            }
          },
          error: (error) => {
            this.isLoading = false;
            console.error('Error creating customer:', error);
            this.errorMessage = this.getErrorMessage(error);
          }
        });
      }
    } else {
      this.customerForm.markAllAsTouched();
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

  deleteCustomer(customer: Customer): void {
    if (customer.id && confirm(`Are you sure you want to delete ${customer.name}?`)) {
      this.customerService.deleteCustomer(customer.id).subscribe({
        next: (response) => {
          if (response.codRetorno === 0) {
            this.loadCustomers();
          }
        }
      });
    }
  }

  onPageChange(event: any): void {
    this.currentPage = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadCustomers();
  }
}
