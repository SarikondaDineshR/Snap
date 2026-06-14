"use client";

import { Copy, Download } from "lucide-react";
import { useState } from "react";
import { copyText } from "@/lib/clipboard";
import type { EventItem } from "@/lib/types";

export function QrPanel({ event }: { event: EventItem }) {
  const [copied, setCopied] = useState(false);

  async function copyLink() {
    setCopied(await copyText(event.guestUrl));
    window.setTimeout(() => setCopied(false), 1600);
  }

  return (
    <div className="rounded-3xl bg-white p-5 shadow-soft">
      <div className="rounded-2xl bg-cream p-4">
        <img src={event.qrCodeUrl} alt={`QR code for ${event.name}`} className="mx-auto h-60 w-60 rounded-xl bg-white p-3" />
      </div>
      <div className="mt-4 space-y-3">
        <p className="break-all rounded-xl bg-cream px-4 py-3 text-sm text-cocoa/80">{event.guestUrl}</p>
        <div className="grid grid-cols-2 gap-3">
          <button onClick={copyLink} className="inline-flex items-center justify-center gap-2 rounded-full bg-rosewood px-4 py-3 text-sm font-semibold text-white">
            <Copy size={16} /> {copied ? "Copied" : "Copy Link"}
          </button>
          <a href={event.qrCodeUrl} download className="inline-flex items-center justify-center gap-2 rounded-full border border-rosewood/20 px-4 py-3 text-sm font-semibold text-rosewood">
            <Download size={16} /> QR PNG
          </a>
        </div>
      </div>
    </div>
  );
}
