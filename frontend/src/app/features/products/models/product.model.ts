export interface Product {
  id: string;
  name: string;
  price: number;
  description: string;
}

export interface ProductUpsertPayload {
  name: string;
  price: number;
  description: string | null;
}
