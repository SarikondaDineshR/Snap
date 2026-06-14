"use client";

import { useRouter } from "next/navigation";
import { FormEvent, useState } from "react";
import { Shell } from "@/components/Shell";
import { api } from "@/lib/api";

export default function CreateEventPage() {
  const router = useRouter();
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setLoading(true);
    setError("");
    const form = new FormData(event.currentTarget);

    try {
      const created = await api.createEvent({
        name: String(form.get("name") ?? ""),
        hostName: String(form.get("hostName") ?? ""),
        eventDate: String(form.get("eventDate") ?? ""),
        location: String(form.get("location") ?? ""),
        description: String(form.get("description") ?? "")
      });
      router.push(`/host/events/${created.slug}`);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Could not create event.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <Shell>
      <section className="mx-auto max-w-3xl px-5 pb-16 pt-8">
        <div className="rounded-[2rem] bg-white/85 p-6 shadow-soft sm:p-8">
          <h1 className="font-serif text-4xl text-cocoa">Create your event</h1>
          <p className="mt-3 text-cocoa/70">Generate a guest upload link and QR code immediately.</p>
          <form onSubmit={submit} className="mt-8 grid gap-4">
            <input required name="name" placeholder="Event name" className="rounded-2xl border border-rosewood/15 bg-cream px-4 py-4 outline-none focus:border-rosewood" />
            <input required name="hostName" placeholder="Bride/Groom or host names" className="rounded-2xl border border-rosewood/15 bg-cream px-4 py-4 outline-none focus:border-rosewood" />
            <input required name="eventDate" type="date" className="rounded-2xl border border-rosewood/15 bg-cream px-4 py-4 outline-none focus:border-rosewood" />
            <input required name="location" placeholder="Location" className="rounded-2xl border border-rosewood/15 bg-cream px-4 py-4 outline-none focus:border-rosewood" />
            <textarea name="description" placeholder="Optional description" rows={4} className="rounded-2xl border border-rosewood/15 bg-cream px-4 py-4 outline-none focus:border-rosewood" />
            {error && <p className="rounded-2xl bg-red-50 p-4 text-sm text-red-700">{error}</p>}
            <button disabled={loading} className="rounded-full bg-rosewood px-6 py-4 text-lg font-bold text-white shadow-soft disabled:opacity-60">
              {loading ? "Creating..." : "Create Event"}
            </button>
          </form>
        </div>
      </section>
    </Shell>
  );
}
