"use client";

import Link from "next/link";
import { use, useEffect, useState } from "react";
import { MemoryGrid } from "@/components/MemoryGrid";
import { api, apiBaseUrl } from "@/lib/api";
import type { EventItem, MemoryUpload } from "@/lib/types";

export default function GalleryPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = use(params);
  const [event, setEvent] = useState<EventItem | null>(null);
  const [uploads, setUploads] = useState<MemoryUpload[]>([]);

  useEffect(() => {
    api.getEvent(slug).then(setEvent);
    const loadUploads = () => api.getUploads(slug).then(setUploads).catch(() => undefined);
    loadUploads();
    const interval = window.setInterval(loadUploads, 4000);
    return () => window.clearInterval(interval);
  }, [slug]);

  return (
    <main className="min-h-screen bg-cream px-5 py-8">
      <section className="mx-auto max-w-6xl">
        <div className="mb-8 flex flex-wrap items-end justify-between gap-4">
          <div>
            <Link href={`/events/${slug}`} className="text-sm font-semibold text-rosewood">Back to upload</Link>
            <h1 className="mt-3 font-serif text-4xl text-cocoa">{event?.name ?? "Event gallery"}</h1>
            <p className="mt-2 text-cocoa/70">Shared memories from guests.</p>
          </div>
          <a href={`${apiBaseUrl}/api/events/${slug}/downloads/all`} className="rounded-full bg-rosewood px-5 py-3 font-semibold text-white shadow-soft">
            Download ZIP
          </a>
        </div>
        <MemoryGrid uploads={uploads} />
      </section>
    </main>
  );
}
