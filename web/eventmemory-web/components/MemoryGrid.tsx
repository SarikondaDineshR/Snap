"use client";

import { Download, X } from "lucide-react";
import { useState } from "react";
import { apiBaseUrl, assetUrl } from "@/lib/api";
import type { MemoryUpload } from "@/lib/types";

export function MemoryGrid({ uploads, selectable, selected, onToggle }: {
  uploads: MemoryUpload[];
  selectable?: boolean;
  selected?: Set<string>;
  onToggle?: (id: string) => void;
}) {
  const [active, setActive] = useState<MemoryUpload | null>(null);

  if (uploads.length === 0) {
    return <div className="rounded-2xl border border-dashed border-rosewood/20 bg-white/70 p-8 text-center text-cocoa/70">No memories yet.</div>;
  }

  return (
    <>
      <div className="masonry">
        {uploads.map((upload) => (
          <div key={upload.id} className="masonry-item overflow-hidden rounded-2xl bg-white shadow-soft">
            <button type="button" onClick={() => setActive(upload)} className="block w-full text-left">
              {upload.fileType.startsWith("video/") ? (
                <video src={assetUrl(upload.fileUrl)} className="w-full" muted playsInline />
              ) : (
                <img src={assetUrl(upload.fileUrl)} alt={upload.fileName} className="w-full" loading="lazy" />
              )}
            </button>
            <div className="flex items-center justify-between gap-3 px-4 py-3 text-sm">
              <span className="truncate text-cocoa/70">{upload.uploadedByName ?? "Guest memory"}</span>
              <div className="flex items-center gap-2">
                {selectable && (
                  <input
                    aria-label={`Select ${upload.fileName}`}
                    type="checkbox"
                    checked={selected?.has(upload.id) ?? false}
                    onChange={() => onToggle?.(upload.id)}
                    className="h-5 w-5 accent-rosewood"
                  />
                )}
                <a href={`${apiBaseUrl}/api/uploads/${upload.id}/download`} className="rounded-full bg-cream p-2 text-rosewood" title="Download">
                  <Download size={16} />
                </a>
              </div>
            </div>
          </div>
        ))}
      </div>

      {active && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/85 p-4">
          <button className="absolute right-4 top-4 rounded-full bg-white p-3 text-cocoa" onClick={() => setActive(null)} aria-label="Close preview">
            <X size={22} />
          </button>
          {active.fileType.startsWith("video/") ? (
            <video src={assetUrl(active.fileUrl)} controls autoPlay className="max-h-[86vh] max-w-full rounded-xl" />
          ) : (
            <img src={assetUrl(active.fileUrl)} alt={active.fileName} className="max-h-[86vh] max-w-full rounded-xl object-contain" />
          )}
        </div>
      )}
    </>
  );
}
