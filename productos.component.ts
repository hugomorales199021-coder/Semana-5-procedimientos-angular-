// src/app/components/productos/productos.component.ts
import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ProductoService, Producto } from '../../services/producto.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-productos',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './productos.component.html'
})
export class ProductosComponent implements OnInit {
  productos = signal<Producto[]>([]);
  productoForm: FormGroup;
  cargando = signal<boolean>(false);
  enviando = signal<boolean>(false);
  errorMensaje = signal<string | null>(null);
  exitoMensaje = signal<string | null>(null);

  constructor(
    private fb: FormBuilder,
    private productoService: ProductoService,
    private authService: AuthService,
    private router: Router
  ) {
    this.productoForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.minLength(3)]],
      precio: [null, [Validators.required, Validators.min(0.01)]],
      stock: [null, [Validators.required, Validators.min(0), Validators.pattern('^[0-9]+$')]]
    });
  }

  ngOnInit(): void {
    this.cargarTabla();
  }

  cargarTabla(): void {
    this.cargando.set(true);
    this.productoService.obtenerProductos().subscribe({
      next: (data) => {
        this.productos.set(data);
        this.cargando.set(false);
      },
      error: () => {
        this.errorMensaje.set('No se pudieron cargar los registros.');
        this.cargando.set(false);
      }
    });
  }

  guardarProducto(): void {
    if (this.productoForm.invalid) {
      this.productoForm.markAllAsTouched();
      return;
    }

    this.enviando.set(true);
    this.errorMensaje.set(null);
    this.exitoMensaje.set(null);

    this.productoService.crearProducto(this.productoForm.value).subscribe({
      next: (nuevo) => {
        // Actualizar tabla sin recargar toda la página
        this.productos.update(lista => [...lista, nuevo]);
        this.productoForm.reset();
        this.exitoMensaje.set('Producto registrado exitosamente.');
        this.enviando.set(false);
      },
      error: (err) => {
        this.errorMensaje.set(err.error?.message || 'Error al guardar el producto.');
        this.enviando.set(false);
      }
    });
  }

  cerrarSesion(): void {
    this.authService.logout().subscribe(() => {
      this.router.navigate(['/login']);
    });
  }
}
