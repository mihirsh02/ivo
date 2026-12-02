export interface NavLink {
  label: string;
  href: string;
}

export const NAV_LINKS: NavLink[] = [
  { label: 'Features', href: '/features' },
  { label: 'Ecosystem', href: '/ecosystem' },
  { label: 'Privacy', href: '/privacy' },
  { label: 'Docs', href: '/docs' },
  { label: 'Changelog', href: '/changelog' },
];
