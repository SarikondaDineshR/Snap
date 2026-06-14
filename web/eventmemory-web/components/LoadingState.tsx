export function LoadingState({ label = "Loading..." }: { label?: string }) {
  return <div className="p-8 text-center text-sm text-cocoa/70">{label}</div>;
}
