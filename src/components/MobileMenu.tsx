import { useState, useEffect } from 'react';
import { Menu, X, Download } from 'lucide-react';
import type { NavLink } from '../data/navigation';

interface MobileMenuProps {
  links: NavLink[];
  downloadHref: string;
}

export default function MobileMenu({ links, downloadHref }: MobileMenuProps) {
  const [open, setOpen] = useState(false);

  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setOpen(false);
    };
    if (open) {
      window.addEventListener('keydown', onKeyDown);
      document.body.style.overflow = 'hidden';
    } else {
      document.body.style.overflow = '';
    }
    return () => {
      window.removeEventListener('keydown', onKeyDown);
      document.body.style.overflow = '';
    };
  }, [open]);

  return (
    <div className="md:hidden">
      <button
        type="button"
        onClick={() => setOpen((prev) => !prev)}
        aria-expanded={open}
        aria-controls="mobile-nav-drawer"
        aria-label={open ? 'Close navigation menu' : 'Open navigation menu'}
        className="inline-flex items-center justify-center rounded-lg border border-white/10 bg-white/5 p-2 text-zinc-200 transition-colors hover:bg-white/10"
      >
        {open ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
      </button>

      {open && (
        <div
          id="mobile-nav-drawer"
          className="fixed inset-x-0 top-16 z-50 border-b border-white/10 bg-[#07070a]/95 px-6 py-6 backdrop-blur-xl"
        >
          <nav aria-label="Mobile navigation" className="flex flex-col gap-3">
            {links.map((link) => (
              <a
                key={link.href}
                href={link.href}
                onClick={() => setOpen(false)}
                className="rounded-lg px-3 py-2.5 text-base font-medium text-zinc-200 transition-colors hover:bg-white/5 hover:text-white"
              >
                {link.label}
              </a>
            ))}
            <a
              href={downloadHref}
              onClick={() => setOpen(false)}
              className="mt-2 inline-flex items-center justify-center gap-2 rounded-lg bg-[#ff6363] px-4 py-2.5 text-sm font-semibold text-[#07070a] transition-colors hover:bg-[#ff4d4d]"
            >
              <Download className="h-4 w-4" />
              Download for Windows
            </a>
          </nav>
        </div>
      )}
    </div>
  );
}
