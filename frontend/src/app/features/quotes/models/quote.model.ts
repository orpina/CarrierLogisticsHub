export interface Quote {
  id: string;
  carrierId: string;
  carrierName: string;
  originZipCode: string;
  destinationZipCode: string;
  weight: number;
  totalCost: number;
  createdAt: string;
}

export interface CreateQuoteRequest {
  carrierId: string;
  originZipCode: string;
  destinationZipCode: string;
  weight: number;
}
