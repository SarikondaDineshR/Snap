"use client";

import { Mic, Video } from "lucide-react";
import Link from "next/link";
import { FormEvent, use, useCallback, useEffect, useState } from "react";
import { api } from "@/lib/api";
import type { EventItem, GuestWish } from "@/lib/types";

export default function GuestWallPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = use(params);
  const [event, setEvent] = useState<EventItem | null>(null);
  const [wishes, setWishes] = useState<GuestWish[]>([]);
  const [message, setMessage] = useState("");
  const [guestName, setGuestName] = useState("");

  const load = useCallback(async () => {
    const [eventResult, wishesResult] = await Promise.all([api.getEvent(slug), api.getWishes(slug)]);
    setEvent(eventResult);
    setWishes(wishesResult);
  }, [slug]);

  useEffect(() => {
    load();
    const interval = window.setInterval(load, 5000);
    return () => window.clearInterval(interval);
  }, [load]);

  async function submit(e: FormEvent) {
    e.preventDefault();
    if (!message.trim()) return;
    await api.createWish(slug, { guestName, message });
    setMessage("");
    setGuestName("");
    await load();
  }

  return (
    <main className="min-h-screen bg-cream px-5 py-8">
      <section className="mx-auto max-w-3xl">
        <Link href={`/events/${slug}`} className="text-sm font-semibold text-rosewood">Back to upload</Link>
        <h1 className="mt-3 font-serif text-4xl text-cocoa">{event?.name ?? "Guest Wall"}</h1>
        <p className="mt-2 text-cocoa/70">Leave a wish for the hosts.</p>

        <form onSubmit={submit} className="mt-6 rounded-3xl bg-white p-5 shadow-soft">
          <input value={guestName} onChange={(e) => setGuestName(e.target.value)} placeholder="Your name (optional)" className="mb-3 w-full rounded-2xl border border-rosewood/15 bg-cream px-4 py-3 outline-none focus:border-rosewood" />
          <textarea required value={message} onChange={(e) => setMessage(e.target.value)} placeholder="Write your wish..." rows={4} className="w-full rounded-2xl border border-rosewood/15 bg-cream px-4 py-3 outline-none focus:border-rosewood" />
          <div className="mt-3 grid grid-cols-2 gap-3 text-sm text-cocoa/50">
            <button type="button" disabled className="inline-flex items-center justify-center gap-2 rounded-full border border-dashed border-rosewood/20 px-4 py-3">
              <Mic size={16} /> Audio soon
            </button>
            <button type="button" disabled className="inline-flex items-center justify-center gap-2 rounded-full border border-dashed border-rosewood/20 px-4 py-3">
              <Video size={16} /> Video soon
            </button>
          </div>
          <button className="mt-4 w-full rounded-full bg-rosewood px-5 py-3 font-bold text-white">Post Wish</button>
        </form>

        <div className="mt-8 grid gap-4">
          {wishes.map((wish) => (
            <article key={wish.id} className="rounded-3xl bg-white p-5 shadow-soft">
              <p className="text-lg leading-8 text-cocoa">{wish.message}</p>
              <p className="mt-4 text-sm font-semibold text-rosewood">{wish.guestName ?? "Guest"}</p>
            </article>
          ))}
        </div>
      </section>
    </main>
  );
}
