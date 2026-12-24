// @ts-check
import { defineConfig } from "astro/config";
import tailwindcss from "@tailwindcss/vite";
import press from "@fumapress/astro";

export default defineConfig({
  site: "https://docs.exegia.co",
  redirects: {
    "/auth/plugin/permissions": { status: 308, destination: "/auth/plugin/configuration" },
    "/db": { status: 308, destination: "/data" },
    "/backend": { status: 308, destination: "/api/architecture" },
    "/backend/api": { status: 308, destination: "/api/architecture" },
    "/backend/architecture": { status: 308, destination: "/api/architecture" },
    "/backend/commands": { status: 308, destination: "/api/architecture" },
    "/backend/database": { status: 308, destination: "/api/architecture" },
    "/backend/deployment": { status: 308, destination: "/api/architecture" },
    "/backend/quickstart": { status: 308, destination: "/api/architecture" },
  },
  markdown: { syntaxHighlight: false },
  integrations: [
    press({
      components: "./src/mdx-components.tsx",
      // Sätteri wraps fenced code in a pre. Keep the inner element as code so
      // Fumadocs highlights it and renders exactly one copyable frame.
      mdastPlugins: [{
        name: "fenced-code-element",
        code(node, ctx) {
          ctx.setProperty(node, "data", { hName: "code", ...node.data });
        },
      }],
      collections: { docs: { dir: "content" } },
      lastModified: true,
      includeProcessedMarkdown: true,
    }),
  ],
  vite: {
    plugins: [tailwindcss()],
  },
});
