"use client";

import { use, useEffect, useMemo, useState } from "react";
import { api, assetUrl } from "@/lib/api";
import type { EventItem, MemoryUpload } from "@/lib/types";

export default function SlideshowPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = use(params);
  const [event, setEvent] = useState<EventItem | null>(null);
  const [uploads, setUploads] = useState<MemoryUpload[]>([]);
  const [index, setIndex] = useState(0);

  useEffect(() => {
    api.getEvent(slug).then(setEvent);
    const load = () => api.getUploads(slug).then(setUploads).catch(() => undefined);
    load();
    const poll = window.setInterval(load, 4000);
    return () => window.clearInterval(poll);
  }, [slug]);

  useEffect(() => {
    const timer = window.setInterval(() => setIndex((current) => current + 1), 5000);
    return () => window.clearInterval(timer);
  }, []);

  const current = useMemo(() => uploads.length ? uploads[index % uploads.length] : null, [uploads, index]);

  return (
    <main className="flex min-h-screen items-center justify-center bg-[#130b08] text-white">
      <div className="absolute left-8 top-8 z-10">
        <p className="text-sm uppercase tracking-[0.3em] text-white/60">Live memories from our guests</p>
        <h1 className="mt-3 font-serif text-5xl">{event?.name ?? "EventMemory AI"}</h1>
      </div>
      {current ? (
        current.fileType.startsWith("video/") ? (
          <video key={current.id} src={assetUrl(current.fileUrl)} autoPlay muted playsInline className="h-screen w-screen object-contain" />
        ) : (
          <img key={current.id} src={assetUrl(current.fileUrl)} alt={current.fileName} className="h-screen w-screen object-contain" />
        )
      ) : (
        <div className="mx-auto max-w-2xl px-6 text-center">
          <p className="font-serif text-5xl">Waiting for memories...</p>
          <p className="mt-4 text-xl text-white/70">Scan the event QR code or open the guest link to add photos.</p>
          {event && (
            <div className="mt-8 rounded-3xl bg-white/10 p-5 backdrop-blur">
              <img src={event.qrCodeUrl} alt={`QR code for ${event.name}`} className="mx-auto h-52 w-52 rounded-2xl bg-white p-3" />
              <p className="mt-4 break-all text-sm text-white/70">{event.guestUrl}</p>
            </div>
          )}
        </div>
      )}
    </main>
  );
}
