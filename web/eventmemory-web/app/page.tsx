import { Camera, Download, Images, QrCode } from "lucide-react";
import Link from "next/link";
import { Shell } from "@/components/Shell";

const steps = [
  { icon: QrCode, title: "Scan QR", text: "Guests open the event link instantly from table cards, invites, or signage." },
  { icon: Camera, title: "Take photos", text: "No login, password, or email before upload. Camera-first on mobile." },
  { icon: Images, title: "Memories appear live", text: "Approved photos and videos flow into a shared event album." },
  { icon: Download, title: "Couple downloads album", text: "Hosts can export individual memories or the full ZIP album." }
];

export default function HomePage() {
  return (
    <Shell>
      <section className="mx-auto grid max-w-6xl gap-10 px-5 pb-16 pt-10 lg:grid-cols-[1.05fr_.95fr] lg:items-center">
        <div>
          <p className="mb-4 inline-flex rounded-full bg-white/80 px-4 py-2 text-sm font-semibold text-rosewood shadow-soft">QR-powered event memories</p>
          <h1 className="font-serif text-5xl font-semibold leading-tight text-cocoa sm:text-6xl">EventMemory AI</h1>
          <p className="mt-5 max-w-xl text-2xl text-rosewood">Capture every moment. From every guest.</p>
          <p className="mt-5 max-w-2xl text-lg leading-8 text-cocoa/75">
            Create a wedding or event album in seconds. Guests scan, open camera, upload, and keep celebrating.
          </p>
          <div className="mt-8 flex flex-wrap gap-3">
            <Link href="/create-event" className="rounded-full bg-rosewood px-7 py-4 text-lg font-bold text-white shadow-soft">
              Create Event
            </Link>
            <Link href="/events/ramesh-geeta-wedding" className="rounded-full border border-rosewood/20 bg-white/75 px-7 py-4 text-lg font-semibold text-rosewood">
              View Demo Event
            </Link>
          </div>
          <div className="mt-4 flex flex-wrap gap-2 text-sm">
            <Link href="/events/ramesh-geeta-wedding/gallery" className="rounded-full bg-white/70 px-4 py-2 font-semibold text-rosewood">Demo Gallery</Link>
            <Link href="/events/ramesh-geeta-wedding/slideshow" className="rounded-full bg-white/70 px-4 py-2 font-semibold text-rosewood">Demo Slideshow</Link>
            <Link href="/host/events/ramesh-geeta-wedding" className="rounded-full bg-white/70 px-4 py-2 font-semibold text-rosewood">Demo Host Dashboard</Link>
          </div>
        </div>
        <div className="rounded-[2rem] bg-white/80 p-5 shadow-soft">
          <div className="rounded-[1.5rem] bg-gradient-to-br from-cream via-blush to-[#fde68a] p-8">
            <div className="mx-auto flex h-64 w-64 items-center justify-center rounded-3xl bg-white text-center shadow-soft">
              <div>
                <QrCode className="mx-auto text-rosewood" size={96} />
                <p className="mt-4 font-serif text-2xl text-cocoa">Scan. Upload. Remember.</p>
              </div>
            </div>
          </div>
        </div>
      </section>

      <section className="mx-auto grid max-w-6xl gap-4 px-5 pb-20 sm:grid-cols-2 lg:grid-cols-4">
        {steps.map((step) => (
          <div key={step.title} className="rounded-3xl bg-white/80 p-6 shadow-soft">
            <step.icon className="text-rosewood" size={30} />
            <h2 className="mt-5 font-serif text-2xl text-cocoa">{step.title}</h2>
            <p className="mt-3 leading-7 text-cocoa/70">{step.text}</p>
          </div>
        ))}
      </section>
    </Shell>
  );
}
