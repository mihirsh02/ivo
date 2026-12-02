import { defineConfig } from 'astro/config';
import react from '@astrojs/react';
import mdx from '@astrojs/mdx';
import sitemap from '@astrojs/sitemap';
import tailwindcss from '@tailwindcss/vite';

// Configure site and base for GitHub Pages or custom domain.
// Override via SITE_URL and BASE_PATH environment variables in CI if needed.
const site = process.env.SITE_URL || 'https://mihirsh02.github.io';
const base = process.env.BASE_PATH || '/ivo-website';

export default defineConfig({
  site,
  base,
  output: 'static',
  integrations: [
    react(),
    mdx(),
    sitemap(),
  ],
  vite: {
    plugins: [tailwindcss()],
  },
  image: {
    service: {
      entrypoint: 'astro/assets/services/sharp',
    },
  },
});
