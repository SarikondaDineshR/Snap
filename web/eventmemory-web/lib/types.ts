export type EventItem = {
  id: string;
  name: string;
  slug: string;
  hostName: string;
  eventDate: string;
  location: string;
  description?: string | null;
  createdAt: string;
  guestUrl: string;
  qrCodeUrl: string;
};

export type MemoryUpload = {
  id: string;
  fileName: string;
  fileUrl: string;
  fileType: string;
  uploadedByName?: string | null;
  uploadedByEmailOrPhone?: string | null;
  status: "Pending" | "Approved" | "Hidden" | "Deleted";
  createdAt: string;
};

export type GuestWish = {
  id: string;
  guestName?: string | null;
  message: string;
  createdAt: string;
};

export type UploadStats = {
  totalUploads: number;
  guestCount: number;
};
