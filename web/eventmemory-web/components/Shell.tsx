import Link from "next/link";
import type { ReactNode } from "react";

export function Shell({ children }: { children: ReactNode }) {
  return (
    <main className="min-h-screen bg-[radial-gradient(circle_at_top_left,#f8d8cf_0,#fff8f1_36%,#fffaf7_100%)]">
      <header className="mx-auto flex w-full max-w-6xl items-center justify-between px-5 py-5">
        <Link href="/" className="font-serif text-2xl font-semibold text-rosewood">
          EventMemory AI
        </Link>
        <Link href="/create-event" className="rounded-full bg-rosewood px-5 py-3 text-sm font-semibold text-white shadow-soft transition hover:bg-cocoa">
          Create Event
        </Link>
      </header>
      {children}
    </main>
  );
}
