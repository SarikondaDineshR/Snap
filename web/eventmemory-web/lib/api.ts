import type { EventItem, GuestWish, MemoryUpload, UploadStats } from "./types";

export const apiBaseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5050";

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {})
    },
    cache: "no-store"
  });

  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || `Request failed with ${response.status}`);
  }

  return response.json() as Promise<T>;
}

export function assetUrl(fileUrl: string) {
  if (fileUrl.startsWith("http")) return fileUrl;
  return `${apiBaseUrl}${fileUrl}`;
}

export const api = {
  createEvent(input: { name: string; hostName: string; eventDate: string; location: string; description?: string }) {
    return request<EventItem>("/api/events", { method: "POST", body: JSON.stringify(input) });
  },
  getEvent(slug: string) {
    return request<EventItem>(`/api/events/${slug}`);
  },
  getUploads(slug: string, hostView = false) {
    return request<MemoryUpload[]>(`/api/events/${slug}/uploads?hostView=${hostView}`);
  },
  getStats(slug: string) {
    return request<UploadStats>(`/api/events/${slug}/uploads/stats`);
  },
  updateUploadStatus(id: string, status: MemoryUpload["status"]) {
    return request<MemoryUpload>(`/api/uploads/${id}/status`, { method: "PATCH", body: JSON.stringify({ status }) });
  },
  updateGuestInfo(id: string, uploadedByName?: string, uploadedByEmailOrPhone?: string) {
    return request<MemoryUpload>(`/api/uploads/${id}/guest-info`, {
      method: "PATCH",
      body: JSON.stringify({ uploadedByName, uploadedByEmailOrPhone })
    });
  },
  deleteUpload(id: string) {
    return fetch(`${apiBaseUrl}/api/uploads/${id}`, { method: "DELETE" });
  },
  getWishes(slug: string) {
    return request<GuestWish[]>(`/api/events/${slug}/wishes`);
  },
  createWish(slug: string, input: { guestName?: string; message: string }) {
    return request<GuestWish>(`/api/events/${slug}/wishes`, { method: "POST", body: JSON.stringify(input) });
  }
};

export function uploadMemory(
  slug: string,
  file: File,
  onProgress: (progress: number) => void
): Promise<MemoryUpload> {
  return new Promise((resolve, reject) => {
    const form = new FormData();
    form.append("file", file);

    const xhr = new XMLHttpRequest();
    xhr.open("POST", `${apiBaseUrl}/api/events/${slug}/uploads`);
    xhr.upload.onprogress = (event) => {
      if (event.lengthComputable) {
        onProgress(Math.round((event.loaded / event.total) * 100));
      }
    };
    xhr.onload = () => {
      if (xhr.status >= 200 && xhr.status < 300) {
        resolve(JSON.parse(xhr.responseText) as MemoryUpload);
      } else {
        reject(new Error(xhr.responseText || "Upload failed"));
      }
    };
    xhr.onerror = () => reject(new Error("Upload failed. Check your connection and try again."));
    xhr.send(form);
  });
}
