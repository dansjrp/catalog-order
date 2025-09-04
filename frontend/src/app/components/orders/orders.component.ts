import { CommonModule } from '@angular/common';
import { Component, OnInit, TemplateRef, HostListener } from '@angular/core';
import { FormsModule, FormBuilder, FormGroup, FormArray, ReactiveFormsModule, Validators } from '@angular/forms';
import { Order, OrderItem } from '../../models/order.model';
import { Customer } from '../../models/customer.model';
import { Product } from '../../models/product.model';
import { OrderService } from '../../services/order.service';
import { CustomerService } from '../../services/customer.service';
import { ProductService } from '../../services/product.service';
import { BsModalRef, BsModalService, ModalModule } from 'ngx-bootstrap/modal';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    ModalModule
  ],
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.scss']
})
export class OrdersComponent implements OnInit {
  orders: Order[] = [];
  customers: Customer[] = [];
  products: Product[] = [];
  currentPage = 1;
  pageSize = 10;
  totalItems = 0;
  totalPages = 0;
  modalRef?: BsModalRef;
  orderForm: FormGroup;
  editingOrder: Order | null = null;
  errorMessage: string = '';
  isLoading: boolean = false;
  showDropdown: string | null = null; // Track which dropdown is open

  constructor(
    private orderService: OrderService,
    private customerService: CustomerService,
    private productService: ProductService,
    private modalService: BsModalService,
    private formBuilder: FormBuilder
  ) {
    this.orderForm = this.formBuilder.group({
      customerId: ['', [Validators.required]],
      items: this.formBuilder.array([])
    });
  }

  ngOnInit(): void {
    this.loadOrders();
    this.loadCustomers();
    this.loadProducts();
  }

  loadOrders(): void {
    this.orderService.getOrders(this.currentPage, this.pageSize).subscribe({
      next: (response) => {
        if (response.codRetorno === 0 && response.data) {
          this.orders = response.data.items;
          this.totalItems = response.data.totalItems;
          this.totalPages = response.data.totalPages;
        } else {
          console.error('Error loading orders:', response.mensagem);
          this.orders = [];
        }
      },
      error: (error) => {
        console.error('Error loading orders:', error);
        this.orders = [];
      }
    });
  }

  loadCustomers(): void {
    this.customerService.getCustomers(1, 100).subscribe({
      next: (response) => {
        this.customers = response.data.items;
      }
    });
  }

  loadProducts(): void {
    this.productService.getProducts(1, 100).subscribe({
      next: (response) => {
        this.products = response.data.items;
      }
    });
  }

  get items() {
    return this.orderForm.get('items') as FormArray;
  }

  createItem(): FormGroup {
    return this.formBuilder.group({
      productId: ['', [Validators.required]],
      quantity: [1, [Validators.required, Validators.min(1)]]
    });
  }

  addItem(): void {
    this.items.push(this.createItem());
  }

  removeItem(index: number): void {
    this.items.removeAt(index);
  }

  calculateItemSubTotal(item: any): number {
    const product = this.products.find(p => p.id === item.productId);
    return product ? product.price * item.quantity : 0;
  }

  calculateTotal(): number {
    return this.items.controls.reduce((total, control) => {
      return total + this.calculateItemSubTotal(control.value);
    }, 0);
  }

  openOrderModal(template: TemplateRef<any>, order?: Order): void {
    this.errorMessage = ''; // Clear any previous errors
    this.isLoading = false; // Reset loading state
    
    while (this.items.length) {
      this.items.removeAt(0);
    }

    if (order) {
      this.editingOrder = order;
      this.orderForm.patchValue({
        customerId: order.customerId
      });
      order.items.forEach(item => {
        const itemGroup = this.createItem();
        itemGroup.patchValue({
          productId: item.productId,
          quantity: item.quantity
        });
        this.items.push(itemGroup);
      });
    } else {
      this.editingOrder = null;
      this.orderForm.reset();
      this.addItem(); // Add one empty item by default
    }
    this.modalRef = this.modalService.show(template, { class: 'modal-lg' });
  }

  onSubmit(): void {
    if (this.orderForm.valid) {
      this.isLoading = true;
      this.errorMessage = ''; // Clear any previous errors
      
      const formValue = this.orderForm.value;
      const order: Order = {
        customerId: formValue.customerId,
        items: formValue.items.map((item: any) => ({
          productId: item.productId,
          quantity: item.quantity,
          unitPrice: this.products.find(p => p.id === item.productId)?.price || 0
        })),
        totalAmount: this.calculateTotal()
      };
      
      if (this.editingOrder?.id) {
        // Update existing order
        this.orderService.updateOrder(this.editingOrder.id, order).subscribe({
          next: (response) => {
            this.isLoading = false;
            if (response.codRetorno === 0) {
              this.loadOrders();
              this.modalRef?.hide();
            } else {
              this.errorMessage = response.mensagem || 'Failed to update order. Please try again.';
            }
          },
          error: (error) => {
            this.isLoading = false;
            console.error('Error updating order:', error);
            this.errorMessage = this.getErrorMessage(error);
          }
        });
      } else {
        // Create new order
        this.orderService.createOrder(order).subscribe({
          next: (response) => {
            this.isLoading = false;
            if (response.codRetorno === 0) {
              this.loadOrders();
              this.modalRef?.hide();
            } else {
              this.errorMessage = response.mensagem || 'Failed to create order. Please try again.';
            }
          },
          error: (error) => {
            this.isLoading = false;
            console.error('Error creating order:', error);
            this.errorMessage = this.getErrorMessage(error);
          }
        });
      }
    } else {
      // Mark all fields as touched to show validation errors
      this.orderForm.markAllAsTouched();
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

  deleteOrder(order: Order): void {
    if (order.id && confirm(`Are you sure you want to delete order #${order.id}?`)) {
      this.orderService.deleteOrder(order.id).subscribe({
        next: (response) => {
          if (response.codRetorno === 0) {
            this.loadOrders();
          }
        }
      });
    }
  }

  updateOrderStatus(order: Order, newStatus: string): void {
    if (!order.id || order.status === newStatus) {
      this.showDropdown = null; // Close dropdown
      return; // Don't update if no ID or same status
    }

    // Close dropdown immediately
    this.showDropdown = null;

    if (confirm(`Are you sure you want to change order #${order.id} status to ${newStatus}?`)) {
      this.orderService.updateOrderStatus(order.id, newStatus).subscribe({
        next: (response) => {
          if (response.codRetorno === 0) {
            // Update the local order status immediately for better UX
            order.status = newStatus;
            // Optionally reload all orders to ensure consistency
            this.loadOrders();
          } else {
            console.error('Error updating order status:', response.mensagem);
            alert('Failed to update order status: ' + (response.mensagem || 'Unknown error'));
          }
        },
        error: (error) => {
          console.error('Error updating order status:', error);
          const errorMessage = this.getErrorMessage(error);
          alert('Failed to update order status: ' + errorMessage);
        }
      });
    }
  }

  onPageChange(event: any): void {
    this.currentPage = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadOrders();
  }

  getCustomerName(customerId: string): string {
    return this.customers.find(c => c.id === customerId)?.name || '';
  }

  toggleDropdown(orderId: string | undefined): void {
    if (!orderId) return;
    
    // Close dropdown if clicking on the same one, otherwise open the new one
    this.showDropdown = this.showDropdown === orderId ? null : orderId;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void {
    // Close dropdown when clicking outside
    this.showDropdown = null;
  }
}
