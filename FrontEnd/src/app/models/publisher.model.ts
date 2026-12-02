export interface Publisher {
  publisherId: number;
  name: string;
  publisherName?: string;
  address: string | null;
  phone: string | null;
}

export interface CreatePublisherRequest {
  name: string;
  address: string;
  phone: string;
}

export interface UpdatePublisherRequest {
  name: string;
  address: string;
  phone: string;
}
