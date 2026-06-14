import type { Config } from "tailwindcss";

const config: Config = {
  content: ["./app/**/*.{ts,tsx}", "./components/**/*.{ts,tsx}", "./lib/**/*.{ts,tsx}"],
  theme: {
    extend: {
      colors: {
        cream: "#fff8f1",
        blush: "#f8d8cf",
        rosewood: "#7c2d12",
        champagne: "#f6c987",
        cocoa: "#3d241b"
      },
      boxShadow: {
        soft: "0 18px 60px rgba(124, 45, 18, 0.12)"
      }
    }
  },
  plugins: []
};

export default config;
