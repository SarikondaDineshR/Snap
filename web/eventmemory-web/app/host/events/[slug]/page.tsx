"use client";

import { Copy, Eye, EyeOff, ExternalLink, Trash2 } from "lucide-react";
import Link from "next/link";
import { use, useCallback, useEffect, useMemo, useState } from "react";
import { MemoryGrid } from "@/components/MemoryGrid";
import { QrPanel } from "@/components/QrPanel";
import { api, apiBaseUrl } from "@/lib/api";
import { copyText } from "@/lib/clipboard";
import type { EventItem, GuestWish, MemoryUpload, UploadStats } from "@/lib/types";

export default function HostDashboardPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = use(params);
  const [event, setEvent] = useState<EventItem | null>(null);
  const [uploads, setUploads] = useState<MemoryUpload[]>([]);
  const [wishes, setWishes] = useState<GuestWish[]>([]);
  const [stats, setStats] = useState<UploadStats>({ totalUploads: 0, guestCount: 0 });
  const [selected, setSelected] = useState<Set<string>>(new Set());
  const [copied, setCopied] = useState<string | null>(null);

  const load = useCallback(async () => {
    const [eventResult, uploadResult, statsResult, wishResult] = await Promise.all([
      api.getEvent(slug),
      api.getUploads(slug, true),
      api.getStats(slug),
      api.getWishes(slug)
    ]);
    setEvent(eventResult);
    setUploads(uploadResult);
    setStats(statsResult);
    setWishes(wishResult);
  }, [slug]);

  useEffect(() => {
    load();
    const interval = window.setInterval(load, 5000);
    return () => window.clearInterval(interval);
  }, [load]);

  const visibleUploads = useMemo(() => uploads.filter((u) => u.status !== "Deleted"), [uploads]);
  const approvedUploads = useMemo(() => uploads.filter((u) => u.status === "Approved"), [uploads]);
  const hiddenUploads = useMemo(() => uploads.filter((u) => u.status === "Hidden"), [uploads]);

  async function setStatus(id: string, status: MemoryUpload["status"]) {
    await api.updateUploadStatus(id, status);
    await load();
  }

  async function deleteUpload(id: string) {
    await api.deleteUpload(id);
    await load();
  }

  function toggle(id: string) {
    setSelected((current) => {
      const next = new Set(current);
      next.has(id) ? next.delete(id) : next.add(id);
      return next;
    });
  }

  function downloadSelected() {
    selected.forEach((id) => {
      const link = document.createElement("a");
      link.href = `${apiBaseUrl}/api/uploads/${id}/download`;
      link.download = "";
      link.click();
    });
  }

  async function copyLink(label: string, url: string) {
    const ok = await copyText(url);
    setCopied(ok ? label : "Copy blocked");
    window.setTimeout(() => setCopied(null), 1500);
  }

  if (!event) {
    return <main className="min-h-screen bg-cream p-8 text-center">Loading dashboard...</main>;
  }

  return (
    <main className="min-h-screen bg-cream px-5 py-8">
      <section className="mx-auto max-w-6xl">
        <div className="mb-8 flex flex-wrap items-start justify-between gap-4">
          <div>
            <Link href="/" className="text-sm font-semibold text-rosewood">EventMemory AI</Link>
            <h1 className="mt-3 font-serif text-4xl text-cocoa">{event.name}</h1>
            <p className="mt-2 text-cocoa/70">{event.hostName} | {event.location}</p>
          </div>
          <div className="flex flex-wrap gap-3">
            <Link href={`/events/${event.slug}/gallery`} className="rounded-full border border-rosewood/20 bg-white px-5 py-3 font-semibold text-rosewood">Gallery</Link>
            <Link href={`/events/${event.slug}/slideshow`} className="inline-flex items-center gap-2 rounded-full border border-rosewood/20 bg-white px-5 py-3 font-semibold text-rosewood">
              <ExternalLink size={16} /> Slideshow
            </Link>
            <button onClick={() => copyLink("Guest link copied", event.guestUrl)} className="inline-flex items-center gap-2 rounded-full bg-rosewood px-5 py-3 font-semibold text-white">
              <Copy size={16} /> {copied === "Guest link copied" ? "Copied" : "Copy guest link"}
            </button>
            <button onClick={() => copyLink("Gallery link copied", `${event.guestUrl}/gallery`)} className="inline-flex items-center gap-2 rounded-full bg-cocoa px-5 py-3 font-semibold text-white">
              <Copy size={16} /> {copied === "Gallery link copied" ? "Copied" : "Copy gallery link"}
            </button>
          </div>
        </div>

        {copied === "Copy blocked" && (
          <p className="mb-4 rounded-2xl bg-amber-50 px-4 py-3 text-sm text-amber-800">
            Clipboard access was blocked by the browser. Select and copy the link from the QR panel.
          </p>
        )}

        <div className="grid gap-5 lg:grid-cols-[1fr_340px]">
          <div className="space-y-5">
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-5">
              <div className="rounded-3xl bg-white p-5 shadow-soft"><p className="text-sm text-cocoa/60">Total uploads</p><p className="mt-2 text-4xl font-bold text-rosewood">{stats.totalUploads}</p></div>
              <div className="rounded-3xl bg-white p-5 shadow-soft"><p className="text-sm text-cocoa/60">Approved</p><p className="mt-2 text-4xl font-bold text-rosewood">{approvedUploads.length}</p></div>
              <div className="rounded-3xl bg-white p-5 shadow-soft"><p className="text-sm text-cocoa/60">Hidden</p><p className="mt-2 text-4xl font-bold text-rosewood">{hiddenUploads.length}</p></div>
              <div className="rounded-3xl bg-white p-5 shadow-soft"><p className="text-sm text-cocoa/60">Guest wishes</p><p className="mt-2 text-4xl font-bold text-rosewood">{wishes.length}</p></div>
              <div className="rounded-3xl bg-white p-5 shadow-soft"><p className="text-sm text-cocoa/60">Guests</p><p className="mt-2 text-4xl font-bold text-rosewood">{stats.guestCount}</p></div>
            </div>

            <div className="flex flex-wrap gap-3">
              <button onClick={downloadSelected} disabled={!selected.size} className="rounded-full bg-cocoa px-5 py-3 font-semibold text-white disabled:opacity-50">Download selected</button>
              <a href={`${apiBaseUrl}/api/events/${event.slug}/downloads/all`} className="rounded-full bg-rosewood px-5 py-3 font-semibold text-white">Download all ZIP</a>
              <Link href={`/events/${event.slug}`} className="rounded-full border border-rosewood/20 bg-white px-5 py-3 font-semibold text-rosewood">Guest upload link</Link>
            </div>

            <div className="grid gap-4">
              {visibleUploads.map((upload) => (
                <div key={upload.id} className="rounded-3xl bg-white p-4 shadow-soft">
                  <div className="flex flex-wrap items-center justify-between gap-3">
                    <label className="flex items-center gap-3 text-sm text-cocoa/70">
                      <input type="checkbox" checked={selected.has(upload.id)} onChange={() => toggle(upload.id)} className="h-5 w-5 accent-rosewood" />
                      {upload.uploadedByName ?? "Guest"} | {upload.status}
                    </label>
                    <div className="flex gap-2">
                      <button onClick={() => setStatus(upload.id, "Approved")} className="rounded-full bg-green-50 p-2 text-green-700" title="Approve"><Eye size={16} /></button>
                      <button onClick={() => setStatus(upload.id, "Hidden")} className="rounded-full bg-amber-50 p-2 text-amber-700" title="Hide"><EyeOff size={16} /></button>
                      <button onClick={() => deleteUpload(upload.id)} className="rounded-full bg-red-50 p-2 text-red-700" title="Delete"><Trash2 size={16} /></button>
                    </div>
                  </div>
                </div>
              ))}
            </div>

            <MemoryGrid uploads={visibleUploads} selectable selected={selected} onToggle={toggle} />
          </div>
          <QrPanel event={event} />
        </div>
      </section>
    </main>
  );
}
