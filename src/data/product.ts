export interface FeatureItem {
  id: string;
  title: string;
  description: string;
  category: 'workspace' | 'privacy' | 'ecosystem' | 'models';
  badge?: string;
}

export const PRODUCT_META = {
  name: 'Ivo',
  tagline: 'The local-first AI workspace & developer studio for Windows.',
  version: '1.4.2',
  releaseDate: '2026-11-18',
  minOs: 'Windows 10 (19041+) / Windows 11',
  architecture: 'x64 & ARM64',
  license: 'Proprietary · Free Personal Tier',
  downloadUrl: 'https://github.com/ivo-app/ivo-releases/releases/latest',
  checksumUrl: 'https://github.com/ivo-app/ivo-releases/releases/latest/download/SHA256SUMS.txt',
};

export const FEATURES: FeatureItem[] = [
  {
    id: 'chat-and-code',
    title: 'Unified Chat & Code Modes',
    description:
      'Switch seamlessly between AI chat and a full Code workspace with Files, Git, integrated terminal, and side-by-side agent assistance.',
    category: 'workspace',
    badge: 'Dual Mode',
  },
  {
    id: 'blub-offline',
    title: 'Blub — Offline Built-in Assistant',
    description:
      'Blub lives right inside Ivo and works even offline. Ask how anything in Ivo works, take a guided tour, or trigger local actions.',
    category: 'workspace',
    badge: 'Works Offline',
  },
  {
    id: 'portal-p2p',
    title: 'Portal Private Messaging',
    description:
      'Connect directly with contacts via Portal for private chats and groups without routing your conversations through third-party clouds.',
    category: 'privacy',
  },
  {
    id: 'permissions-applock',
    title: 'Permissions, Activity Log & App Lock',
    description:
      'Inspect exactly what leaves your PC with a transparent activity log, daily spending budgets, and PIN/password auto-lock.',
    category: 'privacy',
    badge: 'Local-First',
  },
  {
    id: 'model-routing',
    title: 'BYOK, Gateways & Smart Routing',
    description:
      'Bring your own keys (OpenAI, Anthropic, Gemini, local models) or gateways (OpenRouter, Vercel, Requesty) with auto-fallbacks and key pools.',
    category: 'models',
  },
  {
    id: 'mcp-cli-extend',
    title: 'MCP Tools, Skills & CLI Agents',
    description:
      'Extend Ivo with MCP servers (GitHub, databases, browsers), reusable Skills, custom Prompts, and CLI tools like Claude Code or Copilot CLI.',
    category: 'ecosystem',
  },
  {
    id: 'daily-tasks-briefing',
    title: "Daily Tasks & Morning Briefing",
    description:
      'Schedule recurring AI prompts for quotes, alerts, or dev updates and roll them into a 12pm morning briefing.',
    category: 'workspace',
  },
  {
    id: 'focus-timer',
    title: 'Built-in Focus Timer',
    description:
      'Stay in flow with 15m–60m focus sessions and a weekly minutes-focused tracker right inside Ivo.',
    category: 'workspace',
  },
  {
    id: 'webhooks-calendar',
    title: 'Webhooks & Calendar',
    description:
      'Send reminders and briefings to Slack or Discord via webhooks, and manage events, dev tasks, and regional calendars.',
    category: 'ecosystem',
  },
];

export const ECOSYSTEM_INTEGRATIONS = [
  {
    name: 'Model Providers & Gateways',
    description: 'OpenAI, Anthropic, Gemini, local models, OpenRouter, Vercel, and Requesty with automatic fallback routing.',
    status: 'Available',
  },
  {
    name: 'Tools (MCP)',
    description: 'Connect Model Context Protocol servers for GitHub, databases, browsers, and local tooling.',
    status: 'Available',
  },
  {
    name: 'CLI Tools & PC Scan',
    description: 'Auto-discover installed AI CLI tools like Claude Code and Copilot CLI right on your PC.',
    status: 'Available',
  },
  {
    name: 'Connections & Prompts',
    description: 'Integrate GitHub, GitLab, and Notion alongside reusable Skills and saved `/` prompts.',
    status: 'Available',
  },
];
