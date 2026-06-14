"use client";

import Link from "next/link";
import { use, useEffect, useState } from "react";
import { GuestUpload } from "@/components/GuestUpload";
import { LoadingState } from "@/components/LoadingState";
import { api } from "@/lib/api";
import type { EventItem } from "@/lib/types";

export default function GuestEventPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = use(params);
  const [event, setEvent] = useState<EventItem | null>(null);

  useEffect(() => {
    api.getEvent(slug).then(setEvent).catch(() => setEvent(null));
  }, [slug]);

  if (!event) return <LoadingState label="Opening event..." />;

  return (
    <main className="min-h-screen bg-[radial-gradient(circle_at_top,#f8d8cf_0,#fff8f1_45%,#fff_100%)] px-5 py-6">
      <section className="mx-auto max-w-xl">
        <div className="mb-6 text-center">
          <p className="text-sm font-semibold uppercase tracking-[0.24em] text-rosewood/70">EventMemory AI</p>
          <h1 className="mt-3 font-serif text-4xl text-cocoa">{event.name}</h1>
          <p className="mt-2 text-cocoa/70">{event.location}</p>
        </div>
        <GuestUpload slug={event.slug} />
        <div className="mt-6 grid grid-cols-2 gap-3">
          <Link href={`/events/${event.slug}/gallery`} className="rounded-full bg-white px-5 py-3 text-center font-semibold text-rosewood shadow-soft">
            View Gallery
          </Link>
          <Link href={`/events/${event.slug}/wall`} className="rounded-full bg-white px-5 py-3 text-center font-semibold text-rosewood shadow-soft">
            Guest Wall
          </Link>
        </div>
      </section>
    </main>
  );
}
