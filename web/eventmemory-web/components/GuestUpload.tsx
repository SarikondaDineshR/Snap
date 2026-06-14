"use client";

import { Camera, ImagePlus, Loader2, Send } from "lucide-react";
import { useRef, useState } from "react";
import { api, uploadMemory } from "@/lib/api";
import { compressImageIfNeeded } from "@/lib/image";
import type { MemoryUpload } from "@/lib/types";

export function GuestUpload({ slug }: { slug: string }) {
  const cameraInput = useRef<HTMLInputElement>(null);
  const galleryInput = useRef<HTMLInputElement>(null);
  const [progress, setProgress] = useState<number | null>(null);
  const [error, setError] = useState("");
  const [lastUpload, setLastUpload] = useState<MemoryUpload | null>(null);
  const [name, setName] = useState("");
  const [contact, setContact] = useState("");
  const [savedInfo, setSavedInfo] = useState(false);

  async function handleFiles(files: FileList | null) {
    if (!files?.length) return;
    setError("");
    setSavedInfo(false);

    for (const raw of Array.from(files)) {
      try {
        setProgress(1);
        const file = await compressImageIfNeeded(raw);
        const uploaded = await uploadMemory(slug, file, setProgress);
        setLastUpload(uploaded);
      } catch (err) {
        setError(err instanceof Error ? err.message : "Upload failed");
      } finally {
        setProgress(null);
      }
    }
  }

  async function saveGuestInfo() {
    if (!lastUpload) return;
    await api.updateGuestInfo(lastUpload.id, name, contact);
    setSavedInfo(true);
  }

  return (
    <section className="space-y-5">
      <input ref={cameraInput} className="hidden" type="file" accept="image/*,video/*" capture="environment" onChange={(e) => handleFiles(e.target.files)} />
      <input ref={galleryInput} className="hidden" type="file" accept="image/*,video/*" multiple onChange={(e) => handleFiles(e.target.files)} />

      <button
        onClick={() => cameraInput.current?.click()}
        className="flex w-full items-center justify-center gap-3 rounded-3xl bg-rosewood px-6 py-6 text-xl font-bold text-white shadow-soft transition active:scale-[0.98]"
      >
        <Camera size={30} /> Open Camera / Upload Photo
      </button>
      <button
        onClick={() => galleryInput.current?.click()}
        className="flex w-full items-center justify-center gap-3 rounded-3xl border border-rosewood/20 bg-white/85 px-6 py-5 text-lg font-semibold text-rosewood"
      >
        <ImagePlus size={26} /> Upload from Gallery
      </button>

      {progress !== null && (
        <div className="rounded-2xl bg-white p-4 shadow-soft">
          <div className="mb-2 flex items-center gap-2 text-sm font-semibold text-cocoa">
            <Loader2 className="animate-spin" size={16} /> Uploading {progress}%
          </div>
          <div className="h-3 overflow-hidden rounded-full bg-cream">
            <div className="h-full rounded-full bg-rosewood transition-all" style={{ width: `${progress}%` }} />
          </div>
        </div>
      )}

      {error && <div className="rounded-2xl bg-red-50 p-4 text-sm text-red-700">{error}</div>}

      {lastUpload && (
        <div className="rounded-3xl bg-white p-5 shadow-soft">
          <p className="text-lg font-bold text-rosewood">Memory uploaded.</p>
          <p className="mt-1 text-sm text-cocoa/70">Optional: add your name or contact so the host knows who shared it.</p>
          <div className="mt-4 grid gap-3">
            <input value={name} onChange={(e) => setName(e.target.value)} placeholder="Your name (optional)" className="rounded-2xl border border-rosewood/15 bg-cream px-4 py-3 outline-none focus:border-rosewood" />
            <input value={contact} onChange={(e) => setContact(e.target.value)} placeholder="Email or phone (optional)" className="rounded-2xl border border-rosewood/15 bg-cream px-4 py-3 outline-none focus:border-rosewood" />
            <button onClick={saveGuestInfo} className="inline-flex items-center justify-center gap-2 rounded-full bg-cocoa px-5 py-3 font-semibold text-white">
              <Send size={16} /> {savedInfo ? "Saved" : "Save Optional Info"}
            </button>
          </div>
        </div>
      )}
    </section>
  );
}
