import { getCollection } from "astro:content";
import { getSlugs } from "fumadocs-core/source";
import { toFumadocsSource } from "@fumadocs/astro/source";
import { createPress } from "@fumapress/astro/config";
import { createOpenAPI } from "fumadocs-openapi/server";
import openapiPlugin from "fumadocs-openapi/press";
import type { Document } from "fumadocs-openapi";
import apiSpec from "./openapi.json";

const openapi = createOpenAPI({ input: { corpora: apiSpec as Document } });

const endpoints = await openapi.staticSource({ baseDir: "libraries/api/endpoints", groupBy: "tag", meta: true });
// Group operations in the sidebar while keeping published operation URLs stable.
for (const file of endpoints.files) {
  if (file.type === "page") {
    file.slugs = ["api", file.path.split("/").pop()!.replace(/\.mdx$/, "")];
  } else if (file.path === "libraries/api/endpoints/meta.json") {
    file.data.title = "Endpoints";
  }
}

const guides = toFumadocsSource(await getCollection("docs"), await getCollection("meta"));
const libraryPaths = new Set(["api", "graphql", "cli", "mcp-tools", "core", "data", "ref", "auth"]);
for (const file of guides.files) {
  if (!libraryPaths.has(file.path.split("/")[0])) continue;
  if (file.type === "page") file.slugs = getSlugs(file.path);
  file.path = "libraries/" + file.path;
}

export default createPress({
  docs: guides,
  openapi: endpoints,
}).plugins(
  openapiPlugin({ server: openapi }),
).config({
  ui: {
    layoutProps: {
      nav: {
        title: <span className="corpora-brand"><img className="corpora-logo-light" src="/corpora-logo-light.svg" width="24" height="24" alt="" /><img className="corpora-logo-dark" src="/corpora-logo-dark.svg" width="24" height="24" alt="" /><span>Corpora</span><b>DOCS</b></span>,
      },
    },
  },
  site: {
    name: "Corpora Docs",
  },
  head: [
    { tag: "link", attrs: { rel: "icon", href: "/favicon.ico", sizes: "32x32" } },
    { tag: "link", attrs: { rel: "icon", href: "/favicon.svg", type: "image/svg+xml" } },
    { tag: "link", attrs: { rel: "apple-touch-icon", href: "/apple-touch-icon.png" } },
  ],
});
