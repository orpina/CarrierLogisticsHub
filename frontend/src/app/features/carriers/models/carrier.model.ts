export interface Carrier {
  id: string;
  name: string;
  baseRate: number;
  isActive: boolean;
  createdAt: string;
}

export interface CreateCarrierRequest {
  name: string;
  baseRate: number;
  isActive: boolean;
}
