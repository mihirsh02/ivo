import { defineConfig } from 'astro/config';
import react from '@astrojs/react';
import mdx from '@astrojs/mdx';
import sitemap from '@astrojs/sitemap';
import tailwindcss from '@tailwindcss/vite';

// Configure site and base for GitHub Pages or custom domain.
// Override via SITE_URL and BASE_PATH environment variables in CI if needed.
// Netlify serves the site from the domain root, so default to '/' there
// (NETLIFY, URL and DEPLOY_PRIME_URL are set automatically in Netlify builds).
const isNetlify = process.env.NETLIFY === 'true';
const netlifyUrl =
  process.env.CONTEXT === 'production' ? process.env.URL : process.env.DEPLOY_PRIME_URL || process.env.URL;
const site = process.env.SITE_URL || (isNetlify && netlifyUrl) || 'https://mihirsh02.github.io';
const base = process.env.BASE_PATH || (isNetlify ? '/' : '/ivo');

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
