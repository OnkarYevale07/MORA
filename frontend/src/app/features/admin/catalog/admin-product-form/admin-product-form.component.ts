import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { LucideAngularModule, Upload, X, Plus, Sparkles } from 'lucide-angular';
import { Product, ProductStatus } from '../../../../core/models/catalog.model';
import { AiService } from '../../../../core/services/ai.service';
import { CatalogService } from '../../../../core/services/catalog.service';
import { ToastService } from '../../../../core/services/toast.service';

@Component({
  selector: 'app-admin-product-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LucideAngularModule],
  templateUrl: './admin-product-form.component.html',
})
export class AdminProductFormComponent {
  readonly catalog = inject(CatalogService);
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);
  private readonly ai = inject(AiService);

  readonly Upload = Upload;
  readonly X = X;
  readonly Plus = Plus;
  readonly Sparkles = Sparkles;
  readonly generatingCopy = signal(false);

  readonly id = input<string | undefined>(undefined);
  readonly existing = signal<Product | undefined>(undefined);
  readonly isEdit = computed(() => Boolean(this.existing()));

  readonly form = this.fb.group({
    name: ['', Validators.required],
    sku: ['', Validators.required],
    categoryId: [this.catalog.categories()[0]?.id ?? '', Validators.required],
    brandId: [this.catalog.brands()[0]?.id ?? '', Validators.required],
    price: [1999, [Validators.required, Validators.min(1)]],
    status: ['active' as ProductStatus],
    shortDescription: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: ['https://images.unsplash.com/photo-1593062096033-9a26b09da705?auto=format&fit=crop&w=1000&q=80', Validators.required],
    variants: this.fb.array([
      this.createVariantGroup('var-new-1', 'Standard', 'SKU-NEW-1', 1999, 20, []),
    ]),
  });

  get variantsArray(): FormArray {
    return this.form.get('variants') as FormArray;
  }

  constructor() {
    this.catalog.ensureCategoriesLoaded();
    this.catalog.ensureBrandsLoaded();

    effect((onCleanup) => {
      const productId = this.id();
      if (!productId) {
        this.existing.set(undefined);
        return;
      }
      const sub = this.catalog.fetchProductByIdOrSlug(productId).subscribe({
        next: (p) => this.existing.set(p),
        error: () => this.existing.set(undefined),
      });
      onCleanup(() => sub.unsubscribe());
    });

    effect(() => {
      const p = this.existing();
      if (p) {
        this.form.patchValue({
          name: p.name,
          sku: p.sku,
          categoryId: p.categoryId,
          brandId: p.brandId,
          price: p.price,
          status: p.status,
          shortDescription: p.shortDescription,
          description: p.description,
          imageUrl: p.images[0] ?? '',
        });
        this.variantsArray.clear();
        for (const v of p.variants) {
          const vImages = v.images?.length ? v.images : v.imageUrl ? [v.imageUrl] : [];
          this.variantsArray.push(
            this.createVariantGroup(v.id, v.name, v.sku, v.price, v.stock, vImages)
          );
        }
      }
    });
  }

  private createVariantGroup(
    id: string,
    name: string,
    sku: string,
    price: number,
    stock: number,
    images: string[]
  ) {
    return this.fb.group({
      id: [id],
      name: [name, Validators.required],
      sku: [sku, Validators.required],
      price: [price, Validators.required],
      stock: [stock, Validators.required],
      images: [images],
    });
  }

  addVariant(): void {
    this.variantsArray.push(
      this.createVariantGroup(
        `var-${Date.now()}`,
        '',
        '',
        this.form.value.price ?? 1999,
        10,
        []
      )
    );
  }

  generateWithAi(): void {
    const name = (this.form.value.name ?? '').trim();
    if (!name) {
      this.toast.error('Product name required', 'Enter a product name first to generate AI copy.');
      return;
    }

    const cat = this.catalog.categories().find((c) => c.id === this.form.value.categoryId)?.name;
    const brand = this.catalog.brands().find((b) => b.id === this.form.value.brandId)?.name;

    this.generatingCopy.set(true);
    this.ai
      .generateProductCopy({
        name,
        brandName: brand,
        categoryName: cat,
        price: Number(this.form.value.price ?? 0) || undefined,
      })
      .subscribe({
        next: (res) => {
          this.form.patchValue({
            shortDescription: res.shortDescription ?? this.form.value.shortDescription,
            description: res.description ?? this.form.value.description,
          });
          this.generatingCopy.set(false);
          this.toast.success('AI copy generated');
        },
        error: () => {
          this.generatingCopy.set(false);
        },
      });
  }

  getVariantImages(index: number): string[] {
    return (this.variantsArray.at(index).get('images')?.value as string[]) ?? [];
  }

  onVariantFilesSelected(index: number, event: Event): void {
    const inputEl = event.target as HTMLInputElement;
    const files = inputEl.files;
    if (!files || files.length === 0) return;

    const current = [...this.getVariantImages(index)];
    Array.from(files).forEach((file) => {
      if (!file.type.startsWith('image/')) return;
      const reader = new FileReader();
      reader.onload = () => {
        if (typeof reader.result === 'string') {
          current.push(reader.result);
          this.variantsArray.at(index).get('images')?.setValue([...current]);
        }
      };
      reader.readAsDataURL(file);
    });
    inputEl.value = '';
    this.toast.success('Images added to variant', `${files.length} file(s) selected`);
  }

  addVariantImageUrl(index: number, urlInput: HTMLInputElement): void {
    const url = urlInput.value.trim();
    if (!url) return;
    const current = [...this.getVariantImages(index), url];
    this.variantsArray.at(index).get('images')?.setValue(current);
    urlInput.value = '';
  }

  removeVariantImage(variantIndex: number, imageIndex: number): void {
    const current = this.getVariantImages(variantIndex).filter((_, i) => i !== imageIndex);
    this.variantsArray.at(variantIndex).get('images')?.setValue(current);
  }

  save(): void {
    if (this.form.invalid) return;
    const v = this.form.value;
    const cat = this.catalog.categories().find((c) => c.id === v.categoryId);
    const brand = this.catalog.brands().find((b) => b.id === v.brandId);
    const prev = this.existing();

    const product: Product = {
      id: prev?.id ?? `prod-${Date.now()}`,
      slug: prev?.slug ?? v.name!.toLowerCase().replace(/[^a-z0-9]+/g, '-'),
      name: v.name!,
      sku: v.sku!,
      categoryId: v.categoryId!,
      categoryName: cat?.name ?? 'Electronics',
      categorySlug: cat?.slug ?? 'electronics',
      brandId: v.brandId!,
      brandName: brand?.name ?? 'Mora Essentials',
      price: Number(v.price),
      originalPrice: prev?.originalPrice,
      discountPercent: prev?.discountPercent,
      rating: prev?.rating ?? 4.8,
      reviewCount: prev?.reviewCount ?? 0,
      images: [v.imageUrl!],
      variants: (v.variants ?? []).map((vr: any) => {
        const imgs: string[] = Array.isArray(vr.images) ? vr.images : [];
        return {
          id: vr.id || `var-${Date.now()}`,
          name: vr.name,
          sku: vr.sku,
          price: Number(vr.price),
          stock: Number(vr.stock),
          imageUrl: imgs[0] ?? prev?.variants.find((pv) => pv.id === vr.id)?.imageUrl,
          images: imgs.length ? imgs : undefined,
          lowStockThreshold: 5,
          active: true,
        };
      }),
      stock: 0,
      status: (v.status as ProductStatus) ?? 'active',
      featured: prev?.featured ?? false,
      isBestSeller: prev?.isBestSeller ?? false,
      isNewArrival: prev?.isNewArrival ?? true,
      shortDescription: v.shortDescription!,
      description: v.description!,
      tags: prev?.tags ?? [],
      specifications: prev?.specifications ?? [],
      deliveryEstimate: prev?.deliveryEstimate ?? '2–4 business days',
      returnWindowDays: prev?.returnWindowDays ?? 14,
      taxRatePercent: prev?.taxRatePercent ?? 18,
      createdAt: prev?.createdAt ?? new Date().toISOString(),
    };

    this.catalog.saveProduct(product);
    this.toast.success(this.isEdit() ? 'Product updated' : 'Product created', product.name);
    this.router.navigate(['/admin/products']);
  }
}
